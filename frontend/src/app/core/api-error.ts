import { HttpErrorResponse } from '@angular/common/http';

/** Erro de um campo enviado. `field` é o nome do campo no JSON. */
export interface ApiFieldError {
  field: string;
  message: string;
  code: string;
}

/** JSON de erro padrão da API. `errors` só vem quando há campos inválidos. */
export interface ApiError {
  message: string;
  code: string;
  errors?: ApiFieldError[];
}

const CONNECTION_ERROR = 'Não foi possível acessar a API. Confira se ela está em execução.';

/** Retorna a mensagem da API ou, se ela não respondeu, uma mensagem de falha de conexão. */
export function getApiErrorMessage(error: unknown): string {
  return getApiError(error)?.message ?? CONNECTION_ERROR;
}

/** Retorna os erros de campo da API ou uma lista vazia, se não houver. */
export function getApiFieldErrors(error: unknown): ApiFieldError[] {
  return getApiError(error)?.errors ?? [];
}

function getApiError(error: unknown): ApiError | null {
  const body: unknown = error instanceof HttpErrorResponse ? error.error : null;

  return isApiError(body) ? body : null;
}

function isApiError(value: unknown): value is ApiError {
  return (
    typeof value === 'object' &&
    value !== null &&
    'message' in value &&
    typeof value.message === 'string' &&
    'code' in value
  );
}
