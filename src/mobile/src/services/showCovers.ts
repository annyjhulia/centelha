/**
 * Resolves the cover image of a show from its title.
 *
 * The real catalog does not serve images (there is no media column in the current schema),
 * so we reuse the local assets that already exist for the known
 * shows and fall back to a neutral placeholder for the rest. When the schema
 * evoluir com URL de imagem, basta trocar `coverFor` por um resolvedor remoto.
 */

import type { ImageSourcePropType } from 'react-native';

const DEFAULT_COVER: ImageSourcePropType = require('../../assets/images/events/cover-placeholder.png');

// Key = normalized title (no accents, no punctuation, uppercase) → local asset.
const COVERS_BY_TITLE: Record<string, ImageSourcePropType> = {
  // New partner curation (real show images).
  'A COR PURPURA O MUSICAL': require('../../assets/images/events/a-cor-purpura-o-musical.jpg'),
  'A NOVICA REBELDE': require('../../assets/images/events/a-novica-rebelde.jpg'),
  'ANTES DO ANO QUE VEM': require('../../assets/images/events/antes-do-ano-que-vem.jpg'),
  'A AUTOESTIMA DO HOMEM HETERO': require('../../assets/images/events/a-autoestima-do-homem-hetero.jpg'),
  'NOSSA HISTORIA COM CHICO BUARQUE': require('../../assets/images/events/nossa-historia-com-chico-buarque.jpg'),
  'ELIS A MUSICAL': require('../../assets/images/events/elis-a-musical.jpg'),
  'ESCAFANDRISTAS': require('../../assets/images/events/escafandristas.jpg'),
  'ESPELHO MAGICO TV GLOBO 60 ANOS O MUSICAL': require('../../assets/images/events/espelho-magico-tv-globo-60-anos-o-musical.jpg'),
  'A ULTIMA SESSAO DE FREUD': require('../../assets/images/events/a-ultima-sessao-de-freud-odilon-wagner-marcello-airoldi.jpg'),
  'MUSICAL HAIRSPRAY': require('../../assets/images/events/musical-hairspray.jpg'),
  'JOHNNY HOOKER VIVER E MORRER DE AMOR NA AMERICA LATINA': require('../../assets/images/events/johnny-hooker-viver-e-morrer-de-amor-na-america-latina.jpg'),
  'KING KONG FRAN': require('../../assets/images/events/king-kong-fran.jpg'),
  'MACACOS': require('../../assets/images/events/macacos.jpg'),
  'MAMMA MIA': require('../../assets/images/events/mamma-mia.jpg'),
  'MUSEU NACIONAL TODAS AS VOZES DO FOGO': require('../../assets/images/events/museu-nacional-todas-as-vozes-do-fogo.jpg'),
  'MARIANNA ARMELLINI EM NINGUEM TA BEM': require('../../assets/images/events/marianna-armellini-ninguem-ta-bem.jpg'),
  'O DEUS DA CARNIFICINA': require('../../assets/images/events/o-deus-da-carnificina.jpg'),
  'VICTOR SARRO O REI DA 5 SERIE': require('../../assets/images/events/victor-sarro-o-rei-da-quinta-serie.jpg'),
  'PORTATIL': require('../../assets/images/events/portatil.jpg'),
  'PRIMA FACIE COM DEBORA FALABELLA': require('../../assets/images/events/prima-facie-com-debora-falabella.jpg'),
  'VIVA A VIDA E UMA FESTA IN CONCERT': require('../../assets/images/events/viva-a-vida-e-uma-festa-in-concert.jpg'),
  'VOZES NEGRAS A FORCA DO CANTO FEMININO': require('../../assets/images/events/vozes-negras-a-forca-do-canto-feminino.jpg'),
  'ZAQUIM': require('../../assets/images/events/zaquim.jpg'),
  // Legacy covers reused for historical catalog titles.
  'BIBI UMA VIDA EM MUSICAL': require('../../assets/images/events/bibi-musical.jpg'),
  'LES MISERABLES': require('../../assets/images/events/les-miserables.jpg'),
  'LAGO DOS CISNES': require('../../assets/images/events/lago-cisnes.jpg'),
  'ROMEU E JULIETA': require('../../assets/images/events/romeu-julieta.jpg'),
  'RENATO RUSSO O MUSICAL': require('../../assets/images/events/renato-russo.jpg'),
};

function normalizeTitle(title: string): string {
  return title
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '') // remove acentos
    .replace(/[^a-zA-Z0-9]+/g, ' ')  // pontuação/traços → espaço
    .trim()
    .replace(/\s+/g, ' ')
    .toUpperCase();
}

export function coverFor(title: string): ImageSourcePropType {
  return COVERS_BY_TITLE[normalizeTitle(title)] ?? DEFAULT_COVER;
}
