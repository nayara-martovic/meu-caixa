import { Component } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { provideDatePicker } from '@shared/helpers/date-picker';
import { InputBase } from '@shared/components/input-base';
import { MonthPicker } from './month-picker/month-picker';

@Component({
  imports: [
    MatInputModule,
    MatFormFieldModule,
    ReactiveFormsModule,
    MatDatepickerModule,
    MonthPicker,
  ],
  providers: [provideDatePicker()],
  selector: 'app-month-input',
  templateUrl: './month-input.html',
})
export class MonthInput extends InputBase<Date | null> {
  protected override getErrorMessage() {
    return this.control().hasError('matDatepickerParse')
      ? 'Use um mês válido, como 01/2027.'
      : super.getErrorMessage();
  }
}
