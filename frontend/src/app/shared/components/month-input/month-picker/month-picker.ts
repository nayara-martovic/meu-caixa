import { AfterContentInit, contentChild, DestroyRef, Directive, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NgControl } from '@angular/forms';
import { DateAdapter, MAT_DATE_FORMATS } from '@angular/material/core';
import { MatDatepicker } from '@angular/material/datepicker';
import { MONTH_FORMATS, MonthAdapter } from '@shared/helpers/date-picker';
import { MonthPickerHeader } from './month-picker-header';

/**
 * Faz o calendário dentro de um `mat-form-field` escolher só mês e ano.
 * O valor do campo é o primeiro dia do mês. Precisa do `provideDatePicker()` no componente.
 */
@Directive({
  selector: 'mat-form-field[appMonthPicker]',
  providers: [
    { provide: DateAdapter, useClass: MonthAdapter },
    { provide: MAT_DATE_FORMATS, useValue: MONTH_FORMATS },
  ],
})
export class MonthPicker implements AfterContentInit {
  private readonly destroyRef = inject(DestroyRef);
  private readonly datepicker = contentChild.required<MatDatepicker<Date>>(MatDatepicker);
  private readonly control = contentChild.required(NgControl);

  public ngAfterContentInit(): void {
    const datepicker = this.datepicker();

    datepicker.startView = 'year';
    datepicker.calendarHeaderComponent = MonthPickerHeader;
    datepicker.monthSelected.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((month) => {
      const { control } = this.control();

      // Marca antes de gravar, para quem observa o valor já saber que foi uma escolha da pessoa.
      control?.markAsDirty();
      control?.setValue(month);
      // Fecha antes de o calendário avançar para os dias.
      datepicker.close();
    });
  }
}
