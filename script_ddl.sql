-- =============================================================
-- PARTE A: Diseño e Interpretación de la Base de Datos
-- DroneInspection - Script DDL PostgreSQL
-- =============================================================

-- Tabla maestra: cabecera de cada ejecución exitosa
CREATE TABLE IF NOT EXISTS tb_master_control (
    id          SERIAL          PRIMARY KEY,
    fecha       TIMESTAMP       NOT NULL DEFAULT NOW(),
    tamano_n    INTEGER         NOT NULL,
    coord_x     INTEGER         NOT NULL,
    coord_y     INTEGER         NOT NULL
);

-- Tabla de detalle: rastro/log de la secuencia de movimientos
CREATE TABLE IF NOT EXISTS tb_det_log (
    id              SERIAL      PRIMARY KEY,
    id_master       INTEGER     NOT NULL REFERENCES tb_master_control(id),
    nro_paso        INTEGER     NOT NULL,
    coord_x         INTEGER     NOT NULL,
    coord_y         INTEGER     NOT NULL
);
