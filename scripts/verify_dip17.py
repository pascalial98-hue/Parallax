"""Check the standard DalamudPackager output, using only the Python standard library."""
import argparse
import hashlib
import json
from pathlib import Path
import zipfile

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('output', type=Path, help='dotnet build output directory')
parser.add_argument('--baseline', type=Path, help='optional tested installer ZIP to compare DLL bytes')
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
expected = json.loads((root / 'Parallax.json').read_text(encoding='utf-8'))
archive = args.output / 'Parallax/latest.zip'
allowed = {'Parallax.dll', 'Parallax.json', 'LICENSE.md', 'NOTICE.md'}

with zipfile.ZipFile(archive) as package:
    assert package.testzip() is None, 'Corrupt package'
    assert len(package.namelist()) == len(allowed), 'Duplicate or unexpected ZIP entries'
    assert set(package.namelist()) == allowed, 'Unexpected package contents / bundled dependencies'
    assert json.loads(package.read('Parallax.json')) == expected, 'Packaged manifest differs from source'
    dll = package.read('Parallax.dll')
    assert dll == (args.output / 'Parallax.dll').read_bytes(), 'Packaged DLL differs from build'
    for name in ('LICENSE.md', 'NOTICE.md'):
        assert package.read(name) == (root / name).read_bytes(), f'{name} differs from source'

assert json.loads((args.output / 'Parallax/Parallax.json').read_text(encoding='utf-8')) == expected
assert {p.name for p in args.output.rglob('*.dll')} == {'Parallax.dll'}, 'Runtime dependencies leaked into output'
assert expected['InternalName'] == 'Parallax'
assert expected['Name'] == 'Parallax'
assert expected['DalamudApiLevel'] == 15

report = {
    'version': expected['AssemblyVersion'],
    'files': sorted(allowed),
    'dll_sha256': hashlib.sha256(dll).hexdigest(),
}
if args.baseline:
    with zipfile.ZipFile(args.baseline) as baseline:
        assert dll == baseline.read('Parallax.dll'), 'DLL differs from tested baseline'
    report['baseline_dll_identical'] = True
print(json.dumps(report, ensure_ascii=False, indent=2))
