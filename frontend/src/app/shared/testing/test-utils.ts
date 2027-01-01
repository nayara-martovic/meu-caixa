import { ComponentFixture } from '@angular/core/testing';

/** Espera as respostas da API e os cliques terminarem e atualiza a tela. */
export async function settle(fixture: ComponentFixture<unknown>): Promise<void> {
  await new Promise((resolve) => setTimeout(resolve));
  fixture.detectChanges();
}

/** Texto da tela toda, com os espaços e quebras de linha repetidos trocados por um espaço. */
export function text(fixture: ComponentFixture<unknown>): string {
  return cleanText(fixture.nativeElement);
}

/** Texto de cada elemento encontrado pelo seletor, como as células de uma tabela. */
export function texts(fixture: ComponentFixture<unknown>, selector: string): string[] {
  const element: HTMLElement = fixture.nativeElement;

  return [...element.querySelectorAll(selector)].map(cleanText);
}

/** Campo do formulário com o `formControlName` informado. */
export function field(fixture: ComponentFixture<unknown>, name: string): HTMLInputElement {
  return fixture.nativeElement.querySelector(`[formControlName="${name}"]`);
}

/** Preenche um campo como se a pessoa tivesse digitado. */
export function fill(fixture: ComponentFixture<unknown>, name: string, value: string): void {
  const input = field(fixture, name);
  input.value = value;
  input.dispatchEvent(new Event('input'));
}

/** Escolhe uma opção de um `mat-select` e devolve o texto de todas as opções da lista. */
export async function select(
  fixture: ComponentFixture<unknown>,
  name: string,
  option: string,
): Promise<string[]> {
  field(fixture, name).querySelector<HTMLElement>('.mat-mdc-select-trigger')!.click();
  await settle(fixture);

  // A lista de opções abre fora do componente, direto no documento.
  const options = [...document.querySelectorAll<HTMLElement>('mat-option')];
  const labels = options.map(cleanText);
  options[labels.indexOf(option)].click();
  await settle(fixture);

  return labels;
}

/** Clica no botão de enviar do formulário. */
export async function submit(fixture: ComponentFixture<unknown>): Promise<void> {
  fixture.nativeElement.querySelector('button[type="submit"]').click();
  await settle(fixture);
}

function cleanText(element: Element): string {
  return element.textContent!.replace(/\s+/g, ' ').trim();
}
