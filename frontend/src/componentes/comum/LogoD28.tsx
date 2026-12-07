import logoOficial from '@/recursos/logo-d28.jpeg';

interface LogoD28Props {
  fundo?: 'claro' | 'escuro';
  alt?: string;
}

export function LogoD28({ fundo = 'claro', alt = 'Logo DZ8 Atacado' }: LogoD28Props) {
  return (
    <img
      src={logoOficial}
      alt={alt}
      className={fundo === 'claro' ? 'logo-imagem-clara' : 'logo-imagem-escura'}
    />
  );
}
