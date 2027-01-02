import { Type } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';

/** Cria um componente com os inputs informados e espera a tela ficar pronta. */
export async function createWithInputs<T>(
  component: Type<T>,
  inputs: Record<string, unknown>,
): Promise<ComponentFixture<T>> {
  const fixture = TestBed.createComponent(component);

  for (const [name, value] of Object.entries(inputs)) {
    fixture.componentRef.setInput(name, value);
  }

  await settle(fixture);

  return fixture;
}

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

/** Campo do `app-*-input` com o `name` informado. */
export function field(fixture: ComponentFixture<unknown>, name: string): HTMLInputElement {
  const element: HTMLElement = fixture.nativeElement;
  const selector = `[name="${name}"]`;
  // No teste do próprio input, o `name` fica no elemento principal.
  const host = element.matches(selector) ? element : element.querySelector(selector);

  if (!host) {
    throw new Error(`Campo "${name}" não encontrado.`);
  }

  return host.querySelector<HTMLInputElement>('input, textarea, mat-select')!;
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
