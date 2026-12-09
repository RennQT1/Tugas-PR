-- =====================================================
-- MIGRASI FASE 4 (jalankan di database sistem_akademik)
-- Prasyarat: migrasi Fase 3 sudah dijalankan.
-- Isi: master_dosen, master_mahasiswa, master_ruang, tabel turunan
--      (fakultas, prodi, dosen, ruang) dan tabel jadwal.
-- Data lama tetap aman. Aman dijalankan berulang.
-- =====================================================

-- 1. Ganti nama tabel lama menjadi master
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM information_schema.columns
               WHERE table_schema = 'public' AND table_name = 'dosen' AND column_name = 'nidn')
       AND to_regclass('public.master_dosen') IS NULL THEN
        ALTER TABLE dosen RENAME TO master_dosen;
        ALTER INDEX IF EXISTS dosen_pkey RENAME TO master_dosen_pkey;
        ALTER INDEX IF EXISTS dosen_nidn_key RENAME TO master_dosen_nidn_key;
        ALTER SEQUENCE IF EXISTS dosen_id_seq RENAME TO master_dosen_id_seq;
    END IF;

    IF to_regclass('public.mahasiswa') IS NOT NULL
       AND to_regclass('public.master_mahasiswa') IS NULL THEN
        ALTER TABLE mahasiswa RENAME TO master_mahasiswa;
        ALTER INDEX IF EXISTS mahasiswa_pkey RENAME TO master_mahasiswa_pkey;
        ALTER INDEX IF EXISTS mahasiswa_npm_key RENAME TO master_mahasiswa_npm_key;
        ALTER SEQUENCE IF EXISTS mahasiswa_id_seq RENAME TO master_mahasiswa_id_seq;
    END IF;
END $$;

-- 2. Master Dosen (+ kolom prodi_id)
CREATE TABLE IF NOT EXISTS master_dosen (
    id        INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nidn      VARCHAR(10)  NOT NULL UNIQUE,
    nama      VARCHAR(100) NOT NULL,
    email     VARCHAR(254) NOT NULL,
    prodi_id  INTEGER      NOT NULL REFERENCES master_prodi(id) ON DELETE RESTRICT
);

ALTER TABLE master_dosen
    ADD COLUMN IF NOT EXISTS prodi_id INTEGER REFERENCES master_prodi(id) ON DELETE RESTRICT;

UPDATE master_dosen
SET prodi_id = (SELECT id FROM master_prodi WHERE kode = 'IF')
WHERE prodi_id IS NULL;

ALTER TABLE master_dosen ALTER COLUMN prodi_id SET NOT NULL;

-- 3. Master Mahasiswa (kolom jurusan diganti prodi_id)
CREATE TABLE IF NOT EXISTS master_mahasiswa (
    id        INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    npm       VARCHAR(10)  NOT NULL UNIQUE,
    nama      VARCHAR(100) NOT NULL,
    email     VARCHAR(254) NOT NULL,
    prodi_id  INTEGER      NOT NULL REFERENCES master_prodi(id) ON DELETE RESTRICT
);

ALTER TABLE master_mahasiswa
    ADD COLUMN IF NOT EXISTS prodi_id INTEGER REFERENCES master_prodi(id) ON DELETE RESTRICT;

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM information_schema.columns
               WHERE table_schema = 'public' AND table_name = 'master_mahasiswa' AND column_name = 'jurusan') THEN
        -- petakan jurusan lama ke prodi berdasarkan nama
        UPDATE master_mahasiswa m
        SET prodi_id = p.id
        FROM master_prodi p
        WHERE m.prodi_id IS NULL AND LOWER(p.nama) = LOWER(m.jurusan);
    END IF;
END $$;

-- yang tidak cocok dikaitkan ke prodi IF (bisa diubah lewat Edit)
UPDATE master_mahasiswa
SET prodi_id = (SELECT id FROM master_prodi WHERE kode = 'IF')
WHERE prodi_id IS NULL;

ALTER TABLE master_mahasiswa ALTER COLUMN prodi_id SET NOT NULL;
ALTER TABLE master_mahasiswa DROP COLUMN IF EXISTS jurusan;

-- 4. Master Ruang (baru)
CREATE TABLE IF NOT EXISTS master_ruang (
    id         INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kode       VARCHAR(10)  NOT NULL UNIQUE,
    nama       VARCHAR(100) NOT NULL,
    kapasitas  INTEGER      NOT NULL CHECK (kapasitas BETWEEN 1 AND 1000)
);

INSERT INTO master_ruang (kode, nama, kapasitas) VALUES
    ('R101', 'Ruang 101', 40),
    ('R102', 'Ruang 102', 40),
    ('LAB1', 'Laboratorium Komputer 1', 30)
ON CONFLICT (kode) DO NOTHING;

-- 5. Tabel turunan: hanya menyimpan referensi ke master
CREATE TABLE IF NOT EXISTS fakultas (
    id                INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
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

-- Daftarkan semua data master yang sudah ada (urutan: induk dulu)
INSERT INTO fakultas (master_fakultas_id) SELECT id FROM master_fakultas ON CONFLICT (master_fakultas_id) DO NOTHING;
INSERT INTO prodi    (master_prodi_id)    SELECT id FROM master_prodi    ON CONFLICT (master_prodi_id)    DO NOTHING;
INSERT INTO dosen    (master_dosen_id)    SELECT id FROM master_dosen    ON CONFLICT (master_dosen_id)    DO NOTHING;
INSERT INTO ruang    (master_ruang_id)    SELECT id FROM master_ruang    ON CONFLICT (master_ruang_id)    DO NOTHING;

-- 6. Jadwal
CREATE TABLE IF NOT EXISTS jadwal (
    id              INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    dosen_id        INTEGER   NOT NULL REFERENCES dosen(id) ON DELETE RESTRICT,
    mata_kuliah_id  INTEGER   NOT NULL REFERENCES master_mata_kuliah(id) ON DELETE RESTRICT,
    ruang_id        INTEGER   NOT NULL REFERENCES ruang(id) ON DELETE RESTRICT,
    waktu_mulai     TIMESTAMP NOT NULL,
    waktu_selesai   TIMESTAMP NOT NULL,
    CHECK (waktu_selesai > waktu_mulai)
);
