import { requisitarApi } from '@/servicos/clienteHttp';
import { RegrasComerciais, StatusSistema } from '@/tipagens/sistema';

export function obterRegrasComerciaisApi(): Promise<RegrasComerciais> {
  return requisitarApi<RegrasComerciais>('/api/regras-comerciais');
}

export function verificarSaudeSistemaApi(): Promise<StatusSistema> {
  return requisitarApi<StatusSistema>('/api/saude');
}
