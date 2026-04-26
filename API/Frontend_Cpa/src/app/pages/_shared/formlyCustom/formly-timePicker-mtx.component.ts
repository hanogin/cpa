import { Component, OnInit } from "@angular/core";
import { MtxDatetimepickerType } from "@ng-matero/extensions/datetimepicker";
import { FieldType, FieldTypeConfig } from "@ngx-formly/core";
import { Observable, startWith, switchMap } from "rxjs";
import * as moment from 'moment'

@Component({
  selector: 'formly-timepicker-mtx',
  template: `
           <mat-form-field appearance="outline">
              <mat-label>{{this.props.label}}</mat-label>
              <mtx-datetimepicker #datetimePicker
                                  [type]="type"
                                  [twelvehour]="false"
                                  [timeInput]="true"></mtx-datetimepicker>
              <input [mtxDatetimepicker]="datetimePicker" [formControl]="formControl"  matInput required>
              <mtx-datetimepicker-toggle [for]="datetimePicker" matSuffix></mtx-datetimepicker-toggle>
            </mat-form-field>
  `,
})
export class FormlyTimePickerMtxComponent extends FieldType<FieldTypeConfig> implements OnInit {

  type: MtxDatetimepickerType = 'time';

  data: Observable<any>;

  ngOnInit() {

    this.formatDate();
  }

  private formatDate(){

    if(this.formControl.value && this.formControl.value!== ''){

      var times = this.formControl.value.split(':');
      var time = moment().set({"hour": times[0], "minute": times[1], "second": 0});
  
      this.formControl.setValue(time.toDate())
    }
  }
}