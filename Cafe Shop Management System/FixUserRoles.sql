-- Run this ONCE in Visual Studio (SQL Server Object Explorer > Coffee.mdf > New Query).
-- Users created from the Register form before the fix have role 'user',
-- and the login only accepts 'Admin' or 'Cashier'.

SELECT id, username, role, status FROM users;

UPDATE users SET role = 'Cashier' WHERE role = 'user' OR role IS NULL OR LTRIM(RTRIM(role)) = '';
UPDATE users SET status = 'Active' WHERE LOWER(LTRIM(RTRIM(status))) = 'active';

SELECT id, username, role, status FROM users;
