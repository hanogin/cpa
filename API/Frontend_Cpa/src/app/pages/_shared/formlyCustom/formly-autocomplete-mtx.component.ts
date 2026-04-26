import { Component, OnInit } from "@angular/core";
import { FieldType, FieldTypeConfig } from "@ngx-formly/core";
import { Observable } from "rxjs";


@Component({
  selector: 'formly-autocomplete-mtx',
  template: `
              <mat-form-field appearance="outline">
              <mat-label>{{this.props.label}}</mat-label>
                <mtx-select [formControl]="formControl" appearance="outline">
                    <mtx-option *ngFor="let value of this.props.data | async" [value]="value.value">
                    {{ value.label }}
                    </mtx-option>
                </mtx-select>
           </mat-form-field>

           <!-- <mtx-select [items]="clientTypes" bindLabel="desc" bindValue="id" [(ngModel)]="model.clientTypeId"
                    name="clientTypeId">
                </mtx-select> -->

  `,
})
export class FormlyAutocompleteMtxComponent extends FieldType<FieldTypeConfig> implements OnInit {

  data: Observable<any>;
  ngOnInit() {
  }
}