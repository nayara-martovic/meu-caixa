import { Component, input } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { InputBase } from '@shared/components/input-base';

@Component({
  imports: [MatInputModule, MatFormFieldModule, ReactiveFormsModule],
  selector: 'app-textarea-input',
  templateUrl: './textarea-input.html',
})
export class TextareaInput extends InputBase<string | null> {
  public readonly rows = input<string>('2');
}
