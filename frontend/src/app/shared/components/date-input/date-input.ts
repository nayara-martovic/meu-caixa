import { Component } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { provideDatePicker } from '@shared/helpers/date-picker';
import { InputBase } from '@shared/components/input-base';

@Component({
  imports: [MatInputModule, MatFormFieldModule, ReactiveFormsModule, MatDatepickerModule],
  providers: [provideDatePicker()],
  selector: 'app-date-input',
  templateUrl: './date-input.html',
})
export class DateInput extends InputBase<Date | null> {}
