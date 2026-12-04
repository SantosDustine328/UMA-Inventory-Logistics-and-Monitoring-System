USE UmaDb;
GO

-- 1. staff.role is now the job title
IF COL_LENGTH('staff','role') IS NOT NULL AND COL_LENGTH('staff','job_title') IS NULL
    EXEC sp_rename 'staff.role', 'job_title', 'COLUMN';
GO

-- 2. farmer.reliability_rating: "85%" text -> 85 number
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'farmer' AND COLUMN_NAME = 'reliability_rating' AND DATA_TYPE LIKE '%char')
BEGIN
    EXEC('UPDATE farmer
          SET reliability_rating = CAST(CASE WHEN v.n IS NULL OR v.n < 0 THEN 0 WHEN v.n > 100 THEN 100 ELSE v.n END AS NVARCHAR(3))
          FROM farmer CROSS APPLY (SELECT TRY_CAST(REPLACE(REPLACE(reliability_rating, ''%'', ''''), '' '', '''') AS INT) AS n) v');
    EXEC('ALTER TABLE farmer ALTER COLUMN reliability_rating TINYINT NOT NULL');
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'ck_farmer_rating')
    ALTER TABLE farmer ADD CONSTRAINT ck_farmer_rating CHECK (reliability_rating BETWEEN 0 AND 100);
GO

-- 3. Copy logins from staff into user_account
INSERT INTO user_account (staff_id, username, pin_hash, role, account_status, pin_failed, locked_until, lock_count)
SELECT x.staff_id,
       CASE WHEN x.rn = 1 THEN x.base ELSE x.base + CAST(x.rn AS NVARCHAR(10)) END,
       x.pin_hash, x.acc_role, 'Active', x.pin_failed, x.locked_until, x.lock_count
FROM (
    SELECT s.staff_id, s.pin_hash, s.pin_failed, s.locked_until, s.lock_count,
           CASE WHEN s.job_title LIKE '%owner%' OR s.job_title LIKE '%manager%' OR s.job_title LIKE '%admin%'
                THEN 'Admin' ELSE 'Staff' END AS acc_role,
           LEFT(LOWER(REPLACE(LTRIM(RTRIM(s.name)), ' ', '.')), 40) AS base,
           ROW_NUMBER() OVER (PARTITION BY LEFT(LOWER(REPLACE(LTRIM(RTRIM(s.name)), ' ', '.')), 40)
                              ORDER BY s.staff_id) AS rn
    FROM staff s
    WHERE s.pin_hash IS NOT NULL
      AND NOT EXISTS (SELECT 1 FROM user_account u WHERE u.staff_id = s.staff_id)
) x;
GO

-- 4. Work out which batches each past sale used (FIFO, same rule your app used)
DELETE FROM stock_out_batch;
GO
;WITH rej AS (
    SELECT stock_in_id, SUM(CAST(ROUND(quantity_kg, 2) AS DECIMAL(18,2))) AS kg
    FROM reject GROUP BY stock_in_id
),
b AS (
    SELECT si.stock_in_id, si.vegetable_id,
           CAST(ROUND(si.quantity_kg, 2) AS DECIMAL(18,2)) - ISNULL(r.kg, 0) AS net,
           ROW_NUMBER() OVER (PARTITION BY si.vegetable_id ORDER BY si.date_received, si.stock_in_id) AS rn
    FROM stock_in si LEFT JOIN rej r ON r.stock_in_id = si.stock_in_id
),
b2 AS (
    SELECT stock_in_id, vegetable_id, net,
           SUM(net) OVER (PARTITION BY vegetable_id ORDER BY rn ROWS UNBOUNDED PRECEDING) AS b_end
    FROM b WHERE net > 0
),
b3 AS (SELECT stock_in_id, vegetable_id, b_end - net AS b_start, b_end FROM b2),
s AS (
    SELECT so.stock_out_id, so.vegetable_id,
           CAST(ROUND(so.quantity_kg, 2) AS DECIMAL(18,2)) AS q,
           SUM(CAST(ROUND(so.quantity_kg, 2) AS DECIMAL(18,2)))
               OVER (PARTITION BY so.vegetable_id ORDER BY so.date_sold, so.stock_out_id ROWS UNBOUNDED PRECEDING) AS s_end
    FROM stock_out so
),
s2 AS (SELECT stock_out_id, vegetable_id, s_end - q AS s_start, s_end FROM s)
INSERT INTO stock_out_batch (stock_out_id, stock_in_id, quantity_kg)
SELECT s2.stock_out_id, b3.stock_in_id, a.kg
FROM s2
JOIN b3 ON b3.vegetable_id = s2.vegetable_id
CROSS APPLY (SELECT (CASE WHEN s2.s_end < b3.b_end THEN s2.s_end ELSE b3.b_end END)
                  - (CASE WHEN s2.s_start > b3.b_start THEN s2.s_start ELSE b3.b_start END) AS kg) a
WHERE a.kg > 0;
GO

-- 5. The app now sets updated_at itself, so the trigger is not needed
DROP TRIGGER IF EXISTS trg_user_account_updated;
GO

-- CHECKS --------------------------------------------------------
SELECT u.user_id, s.name, s.job_title, u.username, u.role FROM user_account u JOIN staff s ON s.staff_id = u.staff_id;
-- must return NO rows:
SELECT v.name, s.sold_kg, a.alloc_kg
FROM vegetable v
CROSS APPLY (SELECT ISNULL(SUM(quantity_kg), 0) AS sold_kg FROM stock_out WHERE vegetable_id = v.vegetable_id) s
CROSS APPLY (SELECT ISNULL(SUM(b.quantity_kg), 0) AS alloc_kg FROM stock_out_batch b
             JOIN stock_in i ON i.stock_in_id = b.stock_in_id WHERE i.vegetable_id = v.vegetable_id) a
WHERE ABS(s.sold_kg - a.alloc_kg) > 0.01;
SELECT name, reliability_rating FROM farmer;
