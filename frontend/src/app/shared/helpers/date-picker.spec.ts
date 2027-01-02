import { TestBed } from '@angular/core/testing';
import { DateAdapter, MAT_NATIVE_DATE_FORMATS } from '@angular/material/core';
import { MONTH_FORMATS, MonthAdapter, provideDatePicker } from './date-picker';

describe('BrazilianDateAdapter', () => {
  let adapter: DateAdapter<Date>;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideDatePicker()] });
    adapter = TestBed.inject<DateAdapter<Date>>(DateAdapter);
  });

  it.each(['02/12/2026', '2/12/2026', '02-12-2026', '02122026'])(
    'deve ler "%s" como 2 de dezembro',
    (value) => {
      const date = adapter.parse(value, null)!;

      expect(adapter.format(date, MAT_NATIVE_DATE_FORMATS.display.dateInput)).toBe('02/12/2026');
    },
  );

  it.each(['31/02/2026', '12/2026', 'abc'])('deve rejeitar "%s"', (value) => {
    expect(adapter.isValid(adapter.parse(value, null)!)).toBe(false);
  });

  it('deve aceitar o campo vazio', () => {
    expect(adapter.parse('', null)).toBeNull();
  });
});

describe('MonthAdapter', () => {
  let adapter: MonthAdapter;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideDatePicker(), MonthAdapter] });
    adapter = TestBed.inject(MonthAdapter);
  });

  it.each(['01/2027', '1/2027', '01-2027', '012027'])('deve ler "%s" como janeiro', (value) => {
    const month = adapter.parse(value)!;

    expect(adapter.format(month, MONTH_FORMATS.display.dateInput)).toBe('01/2027');
  });

  it.each(['13/2027', '00/2027', '15/01/2027', 'abc'])('deve rejeitar "%s"', (value) => {
    expect(adapter.isValid(adapter.parse(value)!)).toBe(false);
  });
});
