/** Nombres de la pantalla original. Solo sirven para exploracion visual.
 * Los identificadores validos para guardar siempre los entrega MySQL. */
export interface ModeloReferencia { readonly codigo: string; readonly nombre: string; }
export interface FamiliaModelos { readonly nombre: string; readonly modelos: readonly ModeloReferencia[]; }

export const FAMILIAS_MODELOS: readonly FamiliaModelos[] = [
  { nombre: 'LITE / FUN', modelos: [
    { codigo: '230DUALLITE', nombre: '230 DUAL Lite' },
    { codigo: '250DUALLITE', nombre: '250 DUAL Lite' },
    { codigo: '250NKLITE', nombre: '250NK Lite' },
    { codigo: '250NKFUN', nombre: '250NK FUN' },
    { codigo: '250SRLITE', nombre: '250SR Lite' },
    { codigo: '250SRFUN', nombre: '250SR FUN' }
  ] },
  { nombre: 'NK', modelos: [
    { codigo: '300NK', nombre: '300NK' }, { codigo: '450NK', nombre: '450NK' },
    { codigo: '675NK', nombre: '675NK' }, { codigo: '800NKADVANCED', nombre: '800NK Advanced' }
  ] },
  { nombre: 'SR', modelos: [
    { codigo: '300SR', nombre: '300SR' }, { codigo: '450SR', nombre: '450SR' },
    { codigo: '450SRS', nombre: '450SR S' }, { codigo: '675SRR', nombre: '675SR-R' }
  ] },
  { nombre: 'MT / TOURING', modelos: [
    { codigo: '450MT', nombre: '450MT' }, { codigo: '700MT', nombre: '700MT' },
    { codigo: '800MTEXPLORE', nombre: '800MT Explore' }, { codigo: '800MTX', nombre: '800MT-X' },
    { codigo: '650GT', nombre: '650GT' }
  ] },
  { nombre: 'CLC / CL-X', modelos: [
    { codigo: '250CLC', nombre: '250CL-C' }, { codigo: '450CLC', nombre: '450CL-C' },
    { codigo: '450CLCBOBBER', nombre: '450CL-C BOBBER' },
    { codigo: '700CLXSPORT', nombre: '700CL-X SPORT' },
    { codigo: '700CLXHERITAGE', nombre: '700CL-X HERITAGE' }
  ] }
];

export function claveModelo(texto: string): string {
  return texto.normalize('NFD').replace(/[\u0300-\u036f]/g, '')
    .toUpperCase().replace(/[^A-Z0-9]/g, '');
}

export interface FotoReferencia { codigoModelo: string; codigoVariante: string; color: string; url: string; }

// Referencias visuales tomadas de Registro_Cliente_Moto_Follow_Motors.zip.
// No constituyen un catalogo autorizable: los IDs para guardar vienen de MySQL.
export const FOTOGRAFIAS: readonly FotoReferencia[] = [
  {"codigoModelo": "250DUALLITE", "codigoVariante": "BLANCO", "color": "BLANCO", "url": "/images/motos/250duallite-250dualblanco.webp"},
  {"codigoModelo": "250DUALLITE", "codigoVariante": "GRIS", "color": "GRIS", "url": "/images/motos/250duallite-250dualgris.webp"},
  {"codigoModelo": "250DUALLITE", "codigoVariante": "VERDE", "color": "VERDE", "url": "/images/motos/250duallite-250dualverde.webp"},
  {"codigoModelo": "250NKLITE", "codigoVariante": "AZUL", "color": "AZUL", "url": "/images/motos/250nklite-nk250azul.webp"},
  {"codigoModelo": "250NKLITE", "codigoVariante": "RUBYRED", "color": "RUBY RED", "url": "/images/motos/250nklite-nk250rubyred.webp"},
  {"codigoModelo": "250NKFUN", "codigoVariante": "AZUL", "color": "AZUL", "url": "/images/motos/250nkfun-250nkazul.webp"},
  {"codigoModelo": "250NKFUN", "codigoVariante": "NEGRONARANJA", "color": "NEGRO NARANJA", "url": "/images/motos/250nkfun-250nknegronaranja.webp"},
  {"codigoModelo": "300NK", "codigoVariante": "AZUL", "color": "AZUL", "url": "/images/motos/300nk-300nkazul.webp"},
  {"codigoModelo": "300NK", "codigoVariante": "NEGRONARANJA", "color": "NEGRO NARANJA", "url": "/images/motos/300nk-300nknegronaranja.webp"},
  {"codigoModelo": "450NK", "codigoVariante": "AZULNEGRA", "color": "AZUL NEGRA", "url": "/images/motos/450nk-450nkazulnegra.webp"},
  {"codigoModelo": "450NK", "codigoVariante": "AZUL", "color": "AZUL", "url": "/images/motos/450nk-450nkazul.webp"},
  {"codigoModelo": "450NK", "codigoVariante": "BLANCANEGRA", "color": "BLANCA NEGRA", "url": "/images/motos/450nk-450nkblancanegra.webp"},
  {"codigoModelo": "675NK", "codigoVariante": "BLANCAAZUL", "color": "BLANCA AZUL", "url": "/images/motos/675nk-675nkblancaazul.webp"},
  {"codigoModelo": "675NK", "codigoVariante": "GRIS", "color": "GRIS", "url": "/images/motos/675nk-675nkgris.webp"},
  {"codigoModelo": "800NKADVANCED", "codigoVariante": "GRIS", "color": "GRIS", "url": "/images/motos/800nkadvanced-800nkgris.webp"},
  {"codigoModelo": "800NKADVANCED", "codigoVariante": "NEGROAZUL", "color": "NEGRO AZUL", "url": "/images/motos/800nkadvanced-800nknegroazul.webp"},
  {"codigoModelo": "250SRLITE", "codigoVariante": "AZUL", "color": "AZUL", "url": "/images/motos/250srlite-250srliteazul.webp"},
  {"codigoModelo": "250SRLITE", "codigoVariante": "ROJA", "color": "ROJA", "url": "/images/motos/250srlite-250srliteroja.webp"},
  {"codigoModelo": "250SRFUN", "codigoVariante": "BLANCO", "color": "BLANCO", "url": "/images/motos/250srfun-250srblanco.webp"},
  {"codigoModelo": "250SRFUN", "codigoVariante": "NEGRO", "color": "NEGRO", "url": "/images/motos/250srfun-250srnegro.webp"},
  {"codigoModelo": "300SR", "codigoVariante": "BLANCO", "color": "BLANCO", "url": "/images/motos/300sr-300srblanco.webp"},
  {"codigoModelo": "300SR", "codigoVariante": "NEGRO", "color": "NEGRO", "url": "/images/motos/300sr-300srnegro.webp"},
  {"codigoModelo": "450SR", "codigoVariante": "BLANCO", "color": "BLANCO", "url": "/images/motos/450sr-450srblanco.webp"},
  {"codigoModelo": "450SR", "codigoVariante": "NEGRO", "color": "NEGRO", "url": "/images/motos/450sr-450srnegro.webp"},
  {"codigoModelo": "450SRS", "codigoVariante": "BLANCADORADO", "color": "BLANCA DORADO", "url": "/images/motos/450srs-450srsblancadorado.webp"},
  {"codigoModelo": "450SRS", "codigoVariante": "NEGROROJO", "color": "NEGRO ROJO", "url": "/images/motos/450srs-450srsnegrorojo.webp"},
  {"codigoModelo": "675SRR", "codigoVariante": "BLANCONEGRO", "color": "BLANCO NEGRO", "url": "/images/motos/675srr-675srrblanconegro.webp"},
  {"codigoModelo": "675SRR", "codigoVariante": "BLANCOROJO", "color": "BLANCO ROJO", "url": "/images/motos/675srr-675srrblancorojo.webp"},
  {"codigoModelo": "675SRR", "codigoVariante": "GRISNEGRO", "color": "GRIS NEGRO", "url": "/images/motos/675srr-675srrgrisnegro.webp"},
  {"codigoModelo": "450MT", "codigoVariante": "AZUL", "color": "AZUL", "url": "/images/motos/450mt-450mtazul.webp"},
  {"codigoModelo": "450MT", "codigoVariante": "GRIS", "color": "GRIS", "url": "/images/motos/450mt-450mtgris.webp"},
  {"codigoModelo": "700MT", "codigoVariante": "BLANCO", "color": "BLANCO", "url": "/images/motos/700mt-700mtblanco.webp"},
  {"codigoModelo": "700MT", "codigoVariante": "NEGRO", "color": "NEGRO", "url": "/images/motos/700mt-700mtnegro.webp"},
  {"codigoModelo": "800MTEXPLORE", "codigoVariante": "EXPBLANCAAZUL", "color": "EXP BLANCA AZUL", "url": "/images/motos/800mtexplore-800mtexpblancaazul.webp"},
  {"codigoModelo": "800MTEXPLORE", "codigoVariante": "EXPNEGRO", "color": "EXP NEGRO", "url": "/images/motos/800mtexplore-800mtexpnegro.webp"},
  {"codigoModelo": "800MTX", "codigoVariante": "XAZUL", "color": "X AZUL", "url": "/images/motos/800mtx-800mtxazul.webp"},
  {"codigoModelo": "800MTX", "codigoVariante": "XNEGRO", "color": "X NEGRO", "url": "/images/motos/800mtx-800mtxnegro.webp"},
  {"codigoModelo": "250CLC", "codigoVariante": "NEGRO", "color": "NEGRO", "url": "/images/motos/250clc-250clcnegro.webp"},
  {"codigoModelo": "250CLC", "codigoVariante": "ROJO", "color": "ROJO", "url": "/images/motos/250clc-250clcrojo.webp"},
  {"codigoModelo": "250CLC", "codigoVariante": "VERDE", "color": "VERDE", "url": "/images/motos/250clc-250clcverde.webp"},
  {"codigoModelo": "450CLC", "codigoVariante": "BLANCONEGRO", "color": "BLANCO NEGRO", "url": "/images/motos/450clc-450clcblanconegro.webp"},
  {"codigoModelo": "450CLC", "codigoVariante": "GRIS", "color": "GRIS", "url": "/images/motos/450clc-450clcgris.webp"},
  {"codigoModelo": "450CLC", "codigoVariante": "NEGRO", "color": "NEGRO", "url": "/images/motos/450clc-450clcnegro.webp"},
  {"codigoModelo": "450CLC", "codigoVariante": "ROJO", "color": "ROJO", "url": "/images/motos/450clc-450clcrojo.webp"},
  {"codigoModelo": "450CLCBOBBER", "codigoVariante": "BOBBERBLANCO", "color": "BOBBER BLANCO", "url": "/images/motos/450clcbobber-450clcbobberblanco.webp"},
  {"codigoModelo": "450CLCBOBBER", "codigoVariante": "BOBBERNEGRO", "color": "BOBBER NEGRO", "url": "/images/motos/450clcbobber-450clcbobbernegro.webp"},
  {"codigoModelo": "700CLXSPORT", "codigoVariante": "BLANCO", "color": "BLANCO", "url": "/images/motos/700clxsport-700clxblanco.webp"},
  {"codigoModelo": "700CLXSPORT", "codigoVariante": "GRIS", "color": "GRIS", "url": "/images/motos/700clxsport-700clxgris.webp"},
  {"codigoModelo": "700CLXHERITAGE", "codigoVariante": "HERITAGEAZUL", "color": "HERITAGE AZUL", "url": "/images/motos/700clxheritage-700clxheritageazul.webp"},
  {"codigoModelo": "700CLXHERITAGE", "codigoVariante": "HERITAGENEGRA", "color": "HERITAGE NEGRA", "url": "/images/motos/700clxheritage-700clxheritagenegra.webp"},
];

/** Fotografía exacta de la variante registrada. Nunca sustituir por otro color. */
export function fotoUnidad(moto: { codigoModelo: string; modelo: string; codigoVariante: string | null; variante: string | null }): string {
  const modelos = [moto.codigoModelo, moto.modelo].map(claveModelo);
  const variantes = [moto.codigoVariante, moto.variante].filter((v): v is string => !!v).map(claveModelo);
  return FOTOGRAFIAS.find(f => modelos.includes(claveModelo(f.codigoModelo)) &&
    (variantes.includes(claveModelo(f.codigoVariante)) || variantes.includes(claveModelo(f.color))))?.url
    ?? '/images/logoFollowMotors.png';
}
