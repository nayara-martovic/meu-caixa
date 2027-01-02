import { Component, input } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { InputBase } from '@shared/components/input-base';

@Component({
  imports: [MatInputModule, MatFormFieldModule, ReactiveFormsModule],
  selector: 'app-number-input',
  templateUrl: './number-input.html',
})
export class NumberInput extends InputBase<number | null> {
  public readonly step = input<string>('1');
  public readonly min = input<string>('0');
}
