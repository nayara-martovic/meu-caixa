import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { DateAdapter } from '@angular/material/core';
import { MatCalendar, MatDatepickerIntl } from '@angular/material/datepicker';
import { MatIconModule } from '@angular/material/icon';

/** Cabeçalho que só troca o ano. O padrão tem um botão que levaria aos dias do mês. */
@Component({
  selector: 'app-month-picker-header',
  imports: [MatButtonModule, MatIconModule],
  templateUrl: './month-picker-header.html',
})
export class MonthPickerHeader {
  private readonly calendar = inject<MatCalendar<Date>>(MatCalendar);
  private readonly dateAdapter = inject<DateAdapter<Date>>(DateAdapter);

  protected readonly intl = inject(MatDatepickerIntl);

  constructor() {
    const changeDetector = inject(ChangeDetectorRef);

    this.calendar.stateChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => changeDetector.markForCheck());
  }

  protected get year(): string {
    return this.dateAdapter.getYearName(this.calendar.activeDate);
  }

  protected changeYear(years: number): void {
    this.calendar.activeDate = this.dateAdapter.addCalendarYears(this.calendar.activeDate, years);
  }
}
