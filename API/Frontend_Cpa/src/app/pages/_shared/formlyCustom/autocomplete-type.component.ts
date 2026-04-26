import { Component, OnInit } from "@angular/core";
import { FieldType, FieldTypeConfig } from "@ngx-formly/core";
import { Observable, startWith, switchMap } from "rxjs";


@Component({
  selector: 'formly-autocomplete-type',
  template: `
      <mat-form-field class="example-full-width">

    <input
      matInput
      [matAutocomplete]="auto"
      [formControl]="formControl"
      [formlyAttributes]="field"
      [placeholder]="props.placeholder"
    />
    <mat-autocomplete #auto="matAutocomplete">
      <mat-option *ngFor="let value of this.props.data | async" [value]="value.value">
        {{ value.label }}
      </mat-option>
    </mat-autocomplete>
   </mat-form-field>
  `,
})
export class AutocompleteTypeComponent extends FieldType<FieldTypeConfig> implements OnInit {
  filter: Observable<any>;
  data: Observable<any>;
  myList;
  ngOnInit() {
    this.props.data;

    // this.filter = this.formControl.valueChanges.pipe(
    //     startWith(''),
    //     switchMap((term) => this.props.filter(term)),
    // );
  }

  onReset(event) {
    this.formControl.reset()
  }
}