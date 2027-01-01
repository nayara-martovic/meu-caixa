/** Converte um id vindo da URL em número. Retorna `undefined` se não for um inteiro positivo. */
export function parseId(value: string | undefined): number | undefined {
  const id = Number(value);

  return Number.isInteger(id) && id > 0 ? id : undefined;
}
