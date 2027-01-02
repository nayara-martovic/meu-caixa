import { Injectable, Provider } from '@angular/core';
import {
  DateAdapter,
  MAT_DATE_LOCALE,
  MAT_NATIVE_DATE_FORMATS,
  MatDateFormats,
  NativeDateAdapter,
  provideNativeDateAdapter,
} from '@angular/material/core';
import { MatDatepickerIntl } from '@angular/material/datepicker';

/** Lê a data digitada como dia/mês/ano. O adaptador padrão leria como mês/dia/ano. */
@Injectable()
export class BrazilianDateAdapter extends NativeDateAdapter {
  public override parse(value: unknown): Date | null {
    if (typeof value !== 'string') {
      return super.parse(value);
    }

    if (!value.trim()) {
      return null;
    }

    const match =
      /^(\d{1,2})[/.-](\d{1,2})[/.-](\d{4})$/.exec(value.trim()) ??
      /^(\d{2})(\d{2})(\d{4})$/.exec(value.trim());

    if (!match) {
      return this.invalid();
    }

    const [day, month, year] = match.slice(1).map(Number);
    const date = new Date(year, month - 1, day);

    // Datas que não existem, como 31/02, viram outro dia no Date.
    return date.getMonth() === month - 1 && date.getDate() === day ? date : this.invalid();
  }
}

/** Lê o mês digitado como mês/ano. */
@Injectable()
export class MonthAdapter extends NativeDateAdapter {
  public override parse(value: unknown): Date | null {
    if (typeof value !== 'string') {
      return super.parse(value);
    }

    if (!value.trim()) {
      return null;
    }

    const match = /^(0?[1-9]|1[0-2])[/.-](\d{4})$|^(0[1-9]|1[0-2])(\d{4})$/.exec(value.trim());

    return match
      ? new Date(Number(match[2] ?? match[4]), Number(match[1] ?? match[3]) - 1, 1)
      : this.invalid();
  }
}

/** Mostra só o mês e o ano no campo, como 01/2027. */
export const MONTH_FORMATS: MatDateFormats = {
  ...MAT_NATIVE_DATE_FORMATS,
  display: {
    ...MAT_NATIVE_DATE_FORMATS.display,
    dateInput: { year: 'numeric', month: '2-digit' },
  },
};

/** Textos do calendário lidos por leitores de tela. */
@Injectable()
export class PortugueseDatepickerIntl extends MatDatepickerIntl {
  public override calendarLabel = 'Calendário';
  public override openCalendarLabel = 'Abrir calendário';
  public override closeCalendarLabel = 'Fechar calendário';
  public override prevMonthLabel = 'Mês anterior';
  public override nextMonthLabel = 'Próximo mês';
  public override prevYearLabel = 'Ano anterior';
  public override nextYearLabel = 'Próximo ano';
  public override prevMultiYearLabel = '24 anos anteriores';
  public override nextMultiYearLabel = 'Próximos 24 anos';
  public override switchToMonthViewLabel = 'Escolher a data';
  public override switchToMultiYearViewLabel = 'Escolher o mês e o ano';
}

/**
 * Configura o calendário do Angular Material em português.
 * Use em `providers` do componente que tem o calendário. No `app.config.ts`, ele seria baixado já na
 * página inicial, que não o usa.
 */
export function provideDatePicker(): Provider[] {
  return [
    provideNativeDateAdapter(),
    { provide: MAT_DATE_LOCALE, useValue: 'pt-BR' },
    { provide: DateAdapter, useClass: BrazilianDateAdapter },
    { provide: MatDatepickerIntl, useClass: PortugueseDatepickerIntl },
  ];
}
