"""Comprobaciones estaticas basicas: NO sustituyen compilacion ni pruebas de integracion."""
from pathlib import Path
import re
import xml.etree.ElementTree as ET

raiz = Path(__file__).resolve().parents[1]
backend = raiz / 'backend' / 'src'
controllers = list((backend / 'FollowMotors.Api' / 'Controllers').glob('*.cs'))
handlers = list((backend / 'FollowMotors.Application' / 'Features').rglob('*Handler.cs'))
assert {c.stem for c in controllers} == {'AuthController','RegistroClienteMotoController','ClienteController','ClientesController','AgendaController','TallerController','ReportesController'}, 'Revisar manualmente Controllers agregados' 
assert handlers, 'No se encontraron Handlers'
for archivo in controllers + handlers:
    codigo = archivo.read_text(encoding='utf-8')
    sin_comentarios = re.sub(r'//[^\n]*', '', codigo)
    assert not re.search(r'\b(DbContext|MySqlConnection|MySqlCommand|SqlConnection)\b', sin_comentarios), archivo
    assert not re.search(r'\b(SELECT|INSERT|UPDATE|DELETE)\s+\w+', sin_comentarios, flags=re.I), archivo
sql = (raiz / 'database' / 'sql' / 'INSTALAR_TODO.sql').read_text(encoding='utf-8')
assert 'numero_cliente BIGINT UNSIGNED NOT NULL AUTO_INCREMENT' in sql
assert 'UNIQUE KEY uq_clientes_numero_cliente' in sql
assert 'INSERT INTO roles' in sql
assert (raiz / 'frontend' / 'src' / 'app' / 'features' / 'navegacion' / 'estructura' / 'estructura.viewmodel.ts').is_file()
panel = (backend / 'FollowMotors.Infrastructure' / 'Persistence' / 'Repositories' / 'MySqlPanelClienteConsultasRepository.cs').read_text()
assert panel.count('(@usuario IS NULL OR c.usuario_id=@usuario)') == 3
assert panel.count('h.fecha_fin IS NULL') == 3
assert 'if (usuarioId == Guid.Empty)' in panel
assert 'ObtenerMotosAsync(conexion, trx, usuarioId, ct)' in panel
assert 'CargarHistorialAsync(conexion, trx, usuarioId, motos, ct)' in panel
assert "t.estado='APROBADO'" in panel
controller = (backend / 'FollowMotors.Api' / 'Controllers' / 'ClienteController.cs').read_text()
assert 'ClaimTypes.NameIdentifier' in controller and 'ConsultarPanelCliente' in controller
assert (raiz / 'frontend' / 'src' / 'app' / 'features' / 'cliente' / 'modelos-vista' / 'panel-cliente.viewmodel.ts').is_file()
assert 'DirectorioGerente' in (backend / 'FollowMotors.Api/Controllers/ClientesController.cs').read_text()
assert 'ConsultarAgendaGerente' in (backend / 'FollowMotors.Api/Controllers/AgendaController.cs').read_text()
for modulo in ['clientes','agenda','taller','reportes']:
    base = raiz / 'frontend/src/app/features' / modulo
    for capa in ['modelos','modelos-vista','servicios','vistas']:
        assert list((base / capa).glob('*.ts')), (modulo,capa)
assert 'CargarCitasAsync(conexion, trx, usuarioId, motos, ct)' in panel
assert 'TallerMecanico' in (backend / 'FollowMotors.Api/Controllers/TallerController.cs').read_text()
assert 'ValidarTaller' in (backend / 'FollowMotors.Api/Controllers/TallerController.cs').read_text()
print(f'OK: {len(controllers)} controllers, {len(handlers)} handlers, instalador y MVVM de navegacion.')

# Dirección exacta de referencias entre proyectos, sin ciclos entre capas.
esperadas = {
    'FollowMotors.Domain': set(),
    'FollowMotors.Application': {'FollowMotors.Domain'},
    'FollowMotors.Infrastructure': {'FollowMotors.Domain', 'FollowMotors.Application'},
    'FollowMotors.Api': {'FollowMotors.Application', 'FollowMotors.Infrastructure'},
}
for nombre, destinos in esperadas.items():
    proyecto = ET.parse(backend / nombre / (nombre + '.csproj'))
    referencias = {Path(x.attrib['Include']).stem for x in proyecto.findall('.//ProjectReference')}
    assert referencias == destinos, (nombre, referencias)
    paquetes = {x.attrib['Include'] for x in proyecto.findall('.//PackageReference')}
    if nombre == 'FollowMotors.Domain': assert not paquetes, (nombre, paquetes)
for nombre in ['FollowMotors.Domain', 'FollowMotors.Application']:
    for archivo in (backend / nombre).rglob('*.cs'):
        texto = archivo.read_text(encoding='utf-8')
        assert not re.search(r'^using\s+(?:MySqlConnector|Microsoft\.AspNetCore|FollowMotors\.(?:Api|Infrastructure))\b', texto, flags=re.M), archivo
        if nombre == 'FollowMotors.Domain':
            assert not re.search(r'^using\s+(?:FollowMotors\.Application|MediatR)\b', texto, flags=re.M), archivo

# El instalador de base nueva es una copia empaquetada de 00 a 05; no debe divergir.
partes = re.split(r'^-- ======= (\S+) =======\s*$', sql, flags=re.M)
assert len(partes) == 13
for i in range(1, len(partes), 2):
    assert partes[i+1].strip() == (raiz / 'database/sql' / partes[i]).read_text(encoding='utf-8').strip(), partes[i]

# Solo el transporte central realiza HTTP; vistas y modelos-vista no lo inyectan.
front = raiz / 'frontend/src/app'
for archivo in front.rglob('*.ts'):
    texto = archivo.read_text(encoding='utf-8')
    if archivo.name != 'api-http.service.ts':
        assert not re.search(r'\bHttpClient\b', texto), archivo
    if archivo.name.endswith('.component.ts') or archivo.name.endswith('.viewmodel.ts'):
        assert not re.search(r'\b(?:HttpClient|fetch)\s*\(', texto), archivo
    for ruta in re.findall(r"(?:from\s*|import\s*\(\s*)['\"](\.[^'\"]+)['\"]", texto):
        candidato = archivo.parent / ruta
        assert candidato.is_file() or candidato.with_suffix(candidato.suffix + '.ts').is_file() or (candidato / 'index.ts').is_file(), (archivo, ruta)
assert not (front / 'features/registro/datos/fotografias.ts').exists()
assert not (front / 'features/registro/datos/familias-modelos.ts').exists()
assert not (front / 'core/services/postventa-http.service.ts').exists()
print('OK: referencias entre capas, transporte HTTP único, imports locales e instalador SQL sincronizado.')


# Estilo de implementación y correspondencia entre archivo y clase.
repositorios = list((backend / 'FollowMotors.Infrastructure' / 'Persistence' / 'Repositories').glob('*.cs'))
for archivo in handlers + repositorios:
    codigo = archivo.read_text(encoding='utf-8')
    assert '=>' not in codigo, f'Sintaxis flecha en {archivo}'
    assert re.search(r'\bclass\s+' + re.escape(archivo.stem) + r'\b', codigo), archivo
for archivo in repositorios:
    codigo = archivo.read_text(encoding='utf-8')
    if re.search(r'\bpublic sealed class\b', codigo):
        assert archivo.stem.endswith('Repository'), archivo
print(f'OK: {len(handlers)} handlers y {len(repositorios)} archivos de repositorios sin sintaxis flecha.')
