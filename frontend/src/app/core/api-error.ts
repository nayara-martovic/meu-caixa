import { HttpErrorResponse } from '@angular/common/http';

/** JSON de erro padrão da API. */
export interface ApiError {
  message: string;
  code: string;
}

const CONNECTION_ERROR = 'Não foi possível acessar a API. Confira se ela está em execução.';

/** Retorna a mensagem da API ou, se ela não respondeu, uma mensagem de falha de conexão. */
export function getApiErrorMessage(error: unknown): string {
  const body: unknown = error instanceof HttpErrorResponse ? error.error : null;

  return isApiError(body) ? body.message : CONNECTION_ERROR;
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
