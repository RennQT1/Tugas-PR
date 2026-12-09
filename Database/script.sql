-- =====================================================
-- Sistem Akademik - skrip database PostgreSQL (INSTALASI BARU)
-- Langkah:
--   1. Buat database dulu (sekali saja):  CREATE DATABASE sistem_akademik;
--   2. Hubungkan ke database sistem_akademik, lalu jalankan skrip ini.
-- Jika database lama sudah punya tabel dosen/mahasiswa/mata_kuliah,
-- pakai migrasi-fase3.sql lalu migrasi-fase4.sql, bukan skrip ini.
-- Aman dijalankan berulang.
-- =====================================================

-- ---------- MASTER (hanya Admin) ----------
CREATE TABLE IF NOT EXISTS master_fakultas (
    id    INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kode  VARCHAR(10)  NOT NULL UNIQUE,
    nama  VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS master_prodi (
    id           INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kode         VARCHAR(10)  NOT NULL UNIQUE,
    nama         VARCHAR(100) NOT NULL,
    jenjang      VARCHAR(10)  NOT NULL,
    fakultas_id  INTEGER      NOT NULL REFERENCES master_fakultas(id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS master_dosen (
    id        INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nidn      VARCHAR(10)  NOT NULL UNIQUE,
    nama      VARCHAR(100) NOT NULL,
    email     VARCHAR(254) NOT NULL,
    prodi_id  INTEGER      NOT NULL REFERENCES master_prodi(id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS master_ruang (
    id         INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kode       VARCHAR(10)  NOT NULL UNIQUE,
    nama       VARCHAR(100) NOT NULL,
    kapasitas  INTEGER      NOT NULL CHECK (kapasitas BETWEEN 1 AND 1000)
);

CREATE TABLE IF NOT EXISTS master_mahasiswa (
    id        INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    npm       VARCHAR(10)  NOT NULL UNIQUE,
    nama      VARCHAR(100) NOT NULL,
    email     VARCHAR(254) NOT NULL,
    prodi_id  INTEGER      NOT NULL REFERENCES master_prodi(id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS master_mata_kuliah (
    id        INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kode      VARCHAR(10)  NOT NULL UNIQUE,
    nama      VARCHAR(100) NOT NULL,
    sks       INTEGER      NOT NULL CHECK (sks BETWEEN 1 AND 6),
    prodi_id  INTEGER      NOT NULL REFERENCES master_prodi(id) ON DELETE RESTRICT
);

-- ---------- TABEL TURUNAN (referensi ke master) ----------
CREATE TABLE IF NOT EXISTS fakultas (
    id                 INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    master_fakultas_id INTEGER NOT NULL UNIQUE REFERENCES master_fakultas(id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS prodi (
    id               INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    master_prodi_id  INTEGER NOT NULL UNIQUE REFERENCES master_prodi(id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS dosen (
    id               INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    master_dosen_id  INTEGER NOT NULL UNIQUE REFERENCES master_dosen(id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS ruang (
    id               INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    master_ruang_id  INTEGER NOT NULL UNIQUE REFERENCES master_ruang(id) ON DELETE RESTRICT
);

-- ---------- JADWAL ----------
CREATE TABLE IF NOT EXISTS jadwal (
    id              INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    dosen_id        INTEGER   NOT NULL REFERENCES dosen(id) ON DELETE RESTRICT,
    mata_kuliah_id  INTEGER   NOT NULL REFERENCES master_mata_kuliah(id) ON DELETE RESTRICT,
    ruang_id        INTEGER   NOT NULL REFERENCES ruang(id) ON DELETE RESTRICT,
    waktu_mulai     TIMESTAMP NOT NULL,
    waktu_selesai   TIMESTAMP NOT NULL,
    CHECK (waktu_selesai > waktu_mulai)
);

-- ---------- DATA AWAL ----------
INSERT INTO master_fakultas (kode, nama) VALUES
    ('FTI', 'Fakultas Teknologi Industri'),
    ('FEB', 'Fakultas Ekonomi dan Bisnis')
ON CONFLICT (kode) DO NOTHING;

INSERT INTO master_prodi (kode, nama, jenjang, fakultas_id)
SELECT v.kode, v.nama, v.jenjang, f.id
FROM (VALUES
    ('IF', 'Teknik Informatika', 'S1', 'FTI'),
    ('SI', 'Sistem Informasi',   'S1', 'FTI'),
    ('MJ', 'Manajemen',          'S1', 'FEB')
) AS v(kode, nama, jenjang, fk)
JOIN master_fakultas f ON f.kode = v.fk
ON CONFLICT (kode) DO NOTHING;

INSERT INTO master_dosen (nidn, nama, email, prodi_id)
SELECT v.nidn, v.nama, v.email, p.id
FROM (VALUES
    ('0412038801', 'Dr. Budi Santoso',      'budi.santoso@kampus.ac.id',   'IF'),
    ('0420058502', 'Siti Rahmawati, M.Kom', 'siti.rahmawati@kampus.ac.id', 'SI'),
    ('0305079003', 'Andi Wijaya, M.T.',     'andi.wijaya@kampus.ac.id',    'IF')
) AS v(nidn, nama, email, pk)
JOIN master_prodi p ON p.kode = v.pk
ON CONFLICT (nidn) DO NOTHING;

INSERT INTO master_ruang (kode, nama, kapasitas) VALUES
    ('R101', 'Ruang 101', 40),
    ('R102', 'Ruang 102', 40),
    ('LAB1', 'Laboratorium Komputer 1', 30)
ON CONFLICT (kode) DO NOTHING;

INSERT INTO master_mahasiswa (npm, nama, email, prodi_id)
SELECT v.npm, v.nama, v.email, p.id
FROM (VALUES
    ('50424001', 'Rina Putri',    'rina.putri@student.kampus.ac.id',    'IF'),
    ('50424002', 'Dimas Pratama', 'dimas.pratama@student.kampus.ac.id', 'SI'),
    ('50424003', 'Salsa Nabila',  'salsa.nabila@student.kampus.ac.id',  'IF')
) AS v(npm, nama, email, pk)
JOIN master_prodi p ON p.kode = v.pk
ON CONFLICT (npm) DO NOTHING;

INSERT INTO master_mata_kuliah (kode, nama, sks, prodi_id)
SELECT v.kode, v.nama, v.sks, p.id
FROM (VALUES
    ('IF101', 'Algoritma dan Pemrograman', 3, 'IF'),
    ('IF205', 'Basis Data',                3, 'IF'),
    ('IF310', 'Pemrograman Web',           3, 'IF')
) AS v(kode, nama, sks, pk)
JOIN master_prodi p ON p.kode = v.pk
ON CONFLICT (kode) DO NOTHING;

-- Daftarkan semua master ke tabel turunan (induk dulu)
INSERT INTO fakultas (master_fakultas_id) SELECT id FROM master_fakultas ON CONFLICT (master_fakultas_id) DO NOTHING;
INSERT INTO prodi    (master_prodi_id)    SELECT id FROM master_prodi    ON CONFLICT (master_prodi_id)    DO NOTHING;
INSERT INTO dosen    (master_dosen_id)    SELECT id FROM master_dosen    ON CONFLICT (master_dosen_id)    DO NOTHING;
INSERT INTO ruang    (master_ruang_id)    SELECT id FROM master_ruang    ON CONFLICT (master_ruang_id)    DO NOTHING;
