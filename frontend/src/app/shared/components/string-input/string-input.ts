import { Component } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { InputBase } from '@shared/components/input-base';

@Component({
  imports: [MatInputModule, MatFormFieldModule, ReactiveFormsModule],
  selector: 'app-string-input',
  templateUrl: './string-input.html',
})
export class StringInput extends InputBase<string | null> {}
