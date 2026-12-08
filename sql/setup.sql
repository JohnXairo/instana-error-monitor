-- ============================================================
-- Setup script — SQL Server 192.168.1.26
-- ============================================================

-- 1. Crear tabla ERRORES (si no existe)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ERRORES' AND xtype='U')
BEGIN
    CREATE TABLE ERRORES (
        CODIGOBANCO   VARCHAR(50)  NOT NULL PRIMARY KEY,
        CCODIGOBANRED VARCHAR(10)  NOT NULL,
        DESCRIPCION   VARCHAR(200) NOT NULL,
        ESTADOBA      VARCHAR(10)  NOT NULL
    );
END

-- 2. Insertar datos iniciales (solo si la tabla está vacía)
IF NOT EXISTS (SELECT 1 FROM ERRORES)
BEGIN
    INSERT INTO ERRORES (CODIGOBANCO, CCODIGOBANRED, DESCRIPCION, ESTADOBA) VALUES
    ('000',                   '0000', 'SU TRANSACCION HA SIDO PROCESADA CORRECTAMENTE',                                                                             'OK'),
    ('isInjectionSql',        '3530', 'TRANSACCION NEGADA POR EL RECEPTOR',                                                                                        'NA'),
    ('999',                   '7300', 'SWITCH NO DISPONIBLE POR EL MOMENTO',                                                                                       'ERR'),
    ('111',                   '7516', 'ERROR DE PROCESOS. REINTENTE NUEVAMENTE',                                                                                    'ERR'),
    ('901',                   '7516', 'ERROR DE PROCESOS. REINTENTE NUEVAMENTE',                                                                                    'ERR'),
    ('FUSE005',               '7803', 'TRANSACCION NO DISPONIBLE, REINTENTE EN UNOS MINUTOS',                                                                       'ERR'),
    ('nullResponseFuseDebit', '7803', 'TRANSACCION NO DISPONIBLE, REINTENTE EN UNOS MINUTOS',                                                                       'ERR'),
    ('8000',                  '8000', 'TARJETA NO EXISTE',                                                                                                         'ERR'),
    ('905',                   '8000', 'TARJETA NO EXISTE',                                                                                                         'NA'),
    ('083',                   '8006', 'MONTO INVALIDO',                                                                                                            'NA'),
    ('005',                   '8018', 'CUENTA NO RELACIONADA',                                                                                                      'NA'),
    ('001',                   '8408', 'TRANSACCION NO PROCESADA, NO CORRESPONDE EL NUMERO DE CUENTA A LA IDENTIFICACION DEL DUENO DE LA CUENTA',                   'NA'),
    ('1010',                  '8408', 'TRANSACCION NO PROCESADA, NO CORRESPONDE EL NUMERO DE CUENTA A LA IDENTIFICACION DEL DUENO DE LA CUENTA',                   'NA'),
    ('ID-9998',               '8408', 'TRANSACCION NO PROCESADA, NO CORRESPONDE EL NUMERO DE CUENTA A LA IDENTIFICACION DEL DUENO DE LA CUENTA',                   'ERR'),
    ('002',                   '8412', 'TRANSACCION DUPLICADA',                                                                                                     'OK'),
    ('8412',                  '8412', 'TRANSACCION DUPLICADA',                                                                                                     'OK');
END
