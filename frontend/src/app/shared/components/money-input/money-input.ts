import { Component, input } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { InputBase } from '@shared/components/input-base';

@Component({
  imports: [MatInputModule, MatFormFieldModule, ReactiveFormsModule],
  selector: 'app-money-input',
  templateUrl: './money-input.html',
})
export class MoneyInput extends InputBase<number | null> {
  public readonly prefix = input<string>('R$');
  public readonly step = input<string>('0.01');
  public readonly min = input<string>('0');
}
