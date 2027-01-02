import { Directive, input } from '@angular/core';
import { FormControl } from '@angular/forms';
import { getValidationMessage } from '@shared/helpers/form-error';

@Directive({ host: { '[attr.name]': 'name()' } })
export abstract class InputBase<T> {
  public readonly label = input.required<string>();
  public readonly name = input.required<string>();
  public readonly control = input.required<FormControl<T>>();
  public readonly hintMessage = input<string>();

  protected getErrorMessage(): string {
    return getValidationMessage(this.control().errors ?? {});
  }
}
