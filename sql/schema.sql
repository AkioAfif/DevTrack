CREATE TYPE status_kontrak AS ENUM 'Fulltime', 'Freelance');    
CREATE TABLE proyek (
    id_proyek   SERIAL PRIMARY KEY,
    nama_proyek VARCHAR(100) NOT NULL UNIQUE,
    client      VARCHAR(100) NOT NULL,
    budget      BIGINT NOT NULL CHECK (budget >= 0)
);

CREATE TABLE developer (
    id_dev         SERIAL PRIMARY KEY,
    nama_dev       VARCHAR(100) NOT NULL,
    id_proyek      INTEGER NOT NULL REFERENCES proyek(id_proyek),
    status_kontrak status_kontrak NOT NULL DEFAULT 'Fulltime',
    fitur_selesai  INTEGER NOT NULL DEFAULT 0 CHECK (fitur_selesai >= 0),
    jumlah_bug     INTEGER NOT NULL DEFAULT 0 CHECK (jumlah_bug >= 0)
);

INSERT INTO proyek (nama_proyek, client, budget) VALUES
    ('Web Company Profile', 'CV Sejahtera', 8000000),
    ('E-Commerce Startup', 'Toko Maju Mundur', 100000000),
    ('Sistem Parkir QR', 'Dinas Perhubungan', 15000000),
    ('AI Fraud Detection', 'Unicorn Fintech', 150000000),
    ('IOT Agriculture App', 'Tani Maju Indonesia', 25000000);

INSERT INTO developer (nama_dev, id_proyek, status_kontrak, fitur_selesai, jumlah_bug) VALUES
    ('Devan', 1, 'Fulltime', 10, 2),
    ('Westley', 2, 'Freelance', 5, 3),
    ('Mulat', 1, 'Fulltime', 9, 1),
    ('Moses', 3, 'Fulltime', 3, 7),
    ('Nia', 2, 'Freelance', 10, 10),
    ('Grace', 4, 'Freelance', 20, 1),
    ('Henry', 5, 'Freelance', 12, 2),
    ('Alice', 4, 'Fulltime', 15, 4);

CREATE OR REPLACE FUNCTION proyek_select()
RETURNS TABLE (
    id_proyek   INTEGER,
    nama_proyek VARCHAR,
    client      VARCHAR,
    budget      BIGINT
)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT p.id_proyek, p.nama_proyek, p.client, p.budget
    FROM proyek p
    ORDER BY p.id_proyek;
END;
$$;

CREATE OR REPLACE FUNCTION dev_select()
RETURNS TABLE (
    id_dev         INTEGER,
    nama_dev       VARCHAR,
    id_proyek      INTEGER,
    nama_proyek    VARCHAR,
    status_kontrak TEXT,
    fitur_selesai  INTEGER,
    jumlah_bug     INTEGER,
    budget         BIGINT
)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT d.id_dev, d.nama_dev, d.id_proyek, p.nama_proyek,
           d.status_kontrak::TEXT, d.fitur_selesai, d.jumlah_bug, p.budget
    FROM developer d
    JOIN proyek p ON p.id_proyek = d.id_proyek
    ORDER BY d.id_dev;
END;
$$;

CREATE OR REPLACE FUNCTION dev_insert(
    _nama      TEXT,
    _id_proyek INTEGER,
    _status    TEXT,
    _fitur     INTEGER,
    _bug       INTEGER
)
RETURNS INTEGER
LANGUAGE plpgsql
AS $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM proyek p WHERE p.id_proyek = _id_proyek) THEN
        RETURN 404;
    END IF;

    INSERT INTO developer (nama_dev, id_proyek, status_kontrak, fitur_selesai, jumlah_bug)
    VALUES (_nama, _id_proyek, _status::status_kontrak, _fitur, _bug);

    RETURN 201;
END;
$$;

CREATE OR REPLACE FUNCTION dev_update(
    _id        INTEGER,
    _nama      TEXT,
    _id_proyek INTEGER,
    _status    TEXT,
    _fitur     INTEGER,
    _bug       INTEGER
)
RETURNS INTEGER
LANGUAGE plpgsql
AS $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM developer d WHERE d.id_dev = _id) THEN
        RETURN 404;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM proyek p WHERE p.id_proyek = _id_proyek) THEN
        RETURN 404;
    END IF;
    UPDATE developer
    SET nama_dev       = _nama,
        id_proyek      = _id_proyek,
        status_kontrak = _status::status_kontrak,
        fitur_selesai  = _fitur,
        jumlah_bug     = _bug
    WHERE id_dev = _id;

    RETURN 200;
END;
$$;

CREATE OR REPLACE FUNCTION dev_delete(_id INTEGER)
RETURNS INTEGER
LANGUAGE plpgsql
AS $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM developer d WHERE d.id_dev = _id) THEN
        RETURN 404;
    END IF;

    DELETE FROM developer WHERE id_dev = _id;

    RETURN 200;
END;
$$;
