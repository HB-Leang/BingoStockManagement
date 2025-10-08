PRAGMA foreign_keys = ON;

-- Table for Units of Measure (UOM)
CREATE TABLE IF NOt EXISTS tbUom (
    uom_id INTEGER PRIMARY KEY AUTOINCREMENT, -- Unique UOM ID
    name TEXT NOT NULL,                      -- UOM name (e.g., "Piece", "Kilogram")
    UNIQUE(name)                             -- Ensure unique UOM names
);

-- Table for Products
CREATE TABLE IF NOt EXISTS tbProduct (
    product_code INTEGER PRIMARY KEY AUTOINCREMENT,         -- Sequential product code (1, 2, 3, ...)
    name TEXT NOT NULL,                      -- Product name (e.g., "Wireless Mouse")
    uom_id INTEGER NOT NULL,         -- Foreign key to UOM
	image_url BLOB,
	min_stock_level NUMERIC,
    stopped_use INTEGER NOT NULL DEFAULT 1,     -- Active status (1 = true, 0 = false)
    FOREIGN KEY (uom_id) REFERENCES tbUom(uom_id),
	CHECK (stopped_use IN (0,1))
);

CREATE TABLE IF NOt EXISTS tbStockIn (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    product_code INTEGER,
    quantity NUMERIC NOT NULL,
    stock_in_date TEXT NOT NULL DEFAULT (datetime('now')),
	last_update TEXT,
    FOREIGN KEY (product_code) REFERENCES tbProduct(product_code),
    CHECK (quantity >= 0)
);

CREATE TABLE IF NOt EXISTS tbStockOut (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    product_code INTEGER,
    quantity NUMERIC NOT NULL,
    is_spoiled NUMERIC NOT NULL DEFAULT 0, -- 1 for spoiled product, 0 for good product
    stock_out_date TEXT NOT NULL DEFAULT (datetime('now')),
	last_update TEXT,
    FOREIGN KEY (product_code) REFERENCES tbProduct(product_code),
    CHECK (quantity >= 0),
    CHECK (is_spoiled IN (0,1))
);

CREATE TABLE IF NOT EXISTS tbStockSummary (
    product_code INTEGER PRIMARY KEY,
    total_stockin NUMERIC DEFAULT 0,
    total_stockout NUMERIC DEFAULT 0,
    total_spoiled NUMERIC DEFAULT 0,
    last_updated TEXT DEFAULT (date('now')),
    FOREIGN KEY (product_code) REFERENCES tbProduct(product_code)
);

CREATE INDEX idx_stockin_product_date ON tbStockIn(product_code, stock_in_date);
CREATE INDEX idx_stockout_product_date ON tbStockOut(product_code, stock_out_date);
CREATE INDEX idx_stockin_product ON tbStockIn(product_code);
CREATE INDEX idx_stockout_product ON tbStockOut(product_code);
CREATE INDEX idx_products_uom ON tbProduct(uom_id);

-- Create Trigger for update

-- Create trigger to update last_update on quantity change
CREATE TRIGGER IF NOT EXISTS trg_update_last_update_stockIn
AFTER UPDATE OF quantity ON tbStockIn
FOR EACH ROW
WHEN NEW.quantity != OLD.quantity
BEGIN
    UPDATE tbStockIn SET last_update = datetime('now', 'localtime') WHERE id = NEW.id;
END;

CREATE TRIGGER IF NOT EXISTS trg_update_last_update_stockOut
AFTER UPDATE OF quantity ON tbStockOut
FOR EACH ROW
WHEN NEW.quantity != OLD.quantity OR NEW.is_spoiled != OLD.is_spoiled
BEGIN
    UPDATE tbStockOut SET last_update = datetime('now', 'localtime') WHERE id = NEW.id;
END;

-- Trigger for update Stock Summary
CREATE TRIGGER IF NOT EXISTS trg_update_stockin_summary
AFTER INSERT ON tbStockIn
BEGIN
    UPDATE tbStockSummary
    SET total_stockin = total_stockin + NEW.quantity,
        last_updated = date('now')
    WHERE product_code = NEW.product_code;
    INSERT OR IGNORE INTO tbStockSummary (product_code, total_stockin)
    VALUES (NEW.product_code, NEW.quantity);
END;

CREATE TRIGGER IF NOT EXISTS trg_update_stockin_summary_on_update
AFTER UPDATE OF quantity ON tbStockIn
BEGIN
    UPDATE tbStockSummary
    SET total_stockin = total_stockin + (NEW.quantity - OLD.quantity),
        last_updated = date('now')
    WHERE product_code = NEW.product_code;
END;

CREATE TRIGGER IF NOT EXISTS trg_update_stockout_summary
AFTER INSERT ON tbStockOut
BEGIN
    UPDATE tbStockSummary
    SET 
        total_stockout = total_stockout + CASE WHEN NEW.is_spoiled = 0 THEN NEW.quantity ELSE 0 END,
        total_spoiled = total_spoiled + CASE WHEN NEW.is_spoiled = 1 THEN NEW.quantity ELSE 0 END,
        last_updated = date('now')
    WHERE product_code = NEW.product_code;
    INSERT OR IGNORE INTO tbStockSummary (product_code, total_stockout, total_spoiled)
    VALUES (NEW.product_code, CASE WHEN NEW.is_spoiled = 0 THEN NEW.quantity ELSE 0 END, CASE WHEN NEW.is_spoiled = 1 THEN NEW.quantity ELSE 0 END);
END;

CREATE TRIGGER IF NOT EXISTS trg_update_stockout_summary_on_update
AFTER UPDATE OF quantity, is_spoiled ON tbStockOut
BEGIN
    UPDATE tbStockSummary
    SET 
        total_stockout = total_stockout + (CASE WHEN NEW.is_spoiled = 0 THEN NEW.quantity ELSE 0 END - CASE WHEN OLD.is_spoiled = 0 THEN OLD.quantity ELSE 0 END),
        total_spoiled = total_spoiled + (CASE WHEN NEW.is_spoiled = 1 THEN NEW.quantity ELSE 0 END - CASE WHEN OLD.is_spoiled = 1 THEN OLD.quantity ELSE 0 END),
        last_updated = date('now')
    WHERE product_code = NEW.product_code;
END;




-- Create view for query

DROP VIEW IF EXISTS "main"."vw_product_stock_summary";
CREATE VIEW vw_product_stock_summary AS
SELECT 
    p.product_code,
    p.name,
    u.name AS uom,
    COALESCE(s.total_stockin, 0) AS total_stockin,
    COALESCE(s.total_stockout,0) AS total_stockout,
    COALESCE(s.total_spoiled, 0) AS total_spoiled,
    (COALESCE(s.total_stockin, 0) - COALESCE(s.total_stockout,0) - COALESCE(s.total_spoiled, 0)) AS remain_stock,
    ((COALESCE(s.total_stockin, 0) - COALESCE(s.total_stockout,0) - COALESCE(s.total_spoiled, 0)) <= p.min_stock_level) AS is_low_stock
FROM tbProduct p
LEFT JOIN tbUom u ON p.uom_id = u.uom_id
LEFT JOIN tbStockSummary s ON p.product_code = s.product_code
WHERE p.stopped_use = 0
ORDER BY p.product_code;

-- Query to show product stock summary in date RANGE
-- SELECT 
-- 	v.product_code,
-- 	v.name,
-- 	v.uom,
-- 	v.total_stockin,
-- 	v.total_stockout,
-- 	v.total_spoiled,
-- 	v.remain_stock,
-- 	v.is_low_stock
-- FROM vw_product_stock_summary v
-- WHERE v.product_code IN (
-- 	SELECT product_code
-- 	FROM tbStockIn
-- 	WHERE stock_in_date >= '2025-09-12 00:00:00'
-- 	  AND stock_in_date <  '2025-09-20 00:00:00'
-- 	UNION ALL
-- 	SELECT product_code
-- 	FROM tbStockOut
-- 	WHERE stock_out_date >= '2025-09-12 00:00:00'
-- 	  AND stock_out_date <  '2025-09-20 00:00:00'
-- );

-- Using CTE for date range filter

-- WITH filtered_stockin AS (
--     SELECT 
--         product_code, 
--         SUM(quantity) AS stockin_sum
--     FROM tbStockIn
--     WHERE stock_in_date >= '2025-09-20' AND stock_in_date < '2025-09-21'
--     GROUP BY product_code
-- ),
-- filtered_stockout AS (
--     SELECT 
--         product_code, 
--         SUM(CASE WHEN is_spoiled = 0 THEN quantity ELSE 0 END) AS stockout_sum,
--         SUM(CASE WHEN is_spoiled = 1 THEN quantity ELSE 0 END) AS spoiled_sum
--     FROM tbStockOut
--     WHERE stock_out_date >= '2025-09-20' AND stock_out_date < '2025-09-21'
--     GROUP BY product_code
-- )
-- SELECT 
--     p.product_code,
--     p.name,
--     u.name AS uom,
--     COALESCE(fsi.stockin_sum, 0) AS total_stockin,
--     COALESCE(fso.stockout_sum, 0) AS total_stockout,
--     COALESCE(fso.spoiled_sum, 0) AS total_spoiled
-- FROM tbProduct p
-- LEFT JOIN tbUom u ON p.uom_id = u.uom_id
-- LEFT JOIN filtered_stockin fsi ON p.product_code = fsi.product_code
-- LEFT JOIN filtered_stockout fso ON p.product_code = fso.product_code
-- WHERE p.stopped_use = 0
-- ORDER BY p.product_code;

-- Populate product into tbStockSummary if neccessary
-- INSERT INTO tbStockSummary (product_code, total_stockin, total_stockout, total_spoiled)
-- SELECT 
--     p.product_code,
--     COALESCE(SUM(si.quantity), 0) AS total_stockin,
--     COALESCE((SELECT SUM(so.quantity) FROM tbStockOut so WHERE so.product_code = p.product_code AND so.is_spoiled = 0), 0) AS total_stockout,
--     COALESCE((SELECT SUM(so.quantity) FROM tbStockOut so WHERE so.product_code = p.product_code AND so.is_spoiled = 1), 0) AS total_spoiled
-- FROM tbProduct p
-- LEFT JOIN tbStockIn si ON p.product_code = si.product_code
-- WHERE p.stopped_use = 0
-- GROUP BY p.product_code;
