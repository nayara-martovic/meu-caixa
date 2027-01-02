import { Component, input } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { InputBase } from '@shared/components/input-base';

@Component({
  imports: [MatSelectModule, MatFormFieldModule, ReactiveFormsModule],
  selector: 'app-select-input',
  templateUrl: './select-input.html',
})
export class SelectInput<T extends object> extends InputBase<string | number | null> {
  public readonly options = input.required<T[]>();
  public readonly keyField = input<keyof T>('id' as keyof T);
  public readonly valueField = input<keyof T>('name' as keyof T);
  public readonly nullableOptionLabel = input<string>();

  protected getOptionKey(option: T): T[keyof T] {
    return option[this.keyField()];
  }

  protected getOptionValue(option: T): T[keyof T] {
    return option[this.valueField()];
  }
}
