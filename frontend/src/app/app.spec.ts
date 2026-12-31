import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';

describe('App', () => {
  it('should link the title to the home page', async () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();

    const link = (fixture.nativeElement as HTMLElement).querySelector('mat-toolbar a');

    expect(link?.textContent).toContain('MeuCaixa');
    expect(link?.getAttribute('href')).toBe('/');
  });
});
