import { Component, Inject, OnInit } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormlyFormOptions, FormlyFieldConfig } from '@ngx-formly/core';
import { DialogFormModel } from 'src/app/_core/models';
import { ApiService, UtilService } from 'src/app/_core/services';
import * as moment from 'moment'
import { MatIconRegistry } from '@angular/material/icon';
import { DomSanitizer } from '@angular/platform-browser';

@Component({
  selector: 'app-dialog-form',
  templateUrl: './dialog-form.component.html',
  styleUrls: ['./dialog-form.component.scss']
})
export class DialogFormComponent implements OnInit {

  title: string;
  message: string;

  form = new FormGroup({});
  model: any = {};
  options: FormlyFormOptions = {};
  fields: FormlyFieldConfig[];
  isEdit: boolean;
  url: string;

  // reciveData:

  constructor(
    public dialogRef: MatDialogRef<DialogFormComponent>,
    @Inject(MAT_DIALOG_DATA) public data: DialogFormModel,
    private apiService: ApiService,
    private utilService: UtilService,
    private matIconRegistry: MatIconRegistry,
    private domSanitizer: DomSanitizer,
  ) {
    this.matIconRegistry.addSvgIcon(
      'cancel',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/cancel.svg')
    );
  }

  ngOnInit(): void {
    this.model = this.data.model
  }


  onSubmit(): void {
    if (this.data.isUpdateInside) {

      let editVal = this.form.value;

      if (this.data.clientId) {
        editVal['clientId'] = this.data.clientId;
      }

      if (this.data.openByUserId) {
        editVal['openByUserId'] = this.data.openByUserId;
      }

      if (this.data.isEdit) {

        if (this.data.isActive) {
          editVal['isActive'] = this.data.isActive;
        }

        editVal[this.data.propFiledNameToUpdate] = this.data.propFiledValue;

        editVal = this.fixDateTime(editVal)
        this.apiService.put(this.data.url + '/' + this.data.propFiledValue, editVal)
          .subscribe(item => this.dialogRef.close(true))
      }
      else {
        editVal = this.fixDateTime(editVal)
        this.apiService.post(this.data.url, editVal)
          .subscribe(item => this.dialogRef.close(true))
      }
    }
    else {
      this.dialogRef.close({ isValid: true, data: this.form.value });
    }
  }

  onDismiss(): void {
    this.dialogRef.close(false);
  }

  private fixDateTime(editVal) {
    if (this.data.url == 'attendance') {
      let newVal = this.utilService.copyObjectToObject(editVal)

      let second = new Date().getUTCSeconds();
      newVal.startTime.setSeconds(second);
      newVal.endTime.setSeconds(second);

      newVal.date = moment(newVal.date).format("YYYY-MM-DD")
      // Time with second for format
      newVal.startTime = moment(newVal.startTime).format("HH:mm:ss")
      newVal.endTime = moment(newVal.endTime).format("HH:mm:ss")

      return newVal;
    }

    return editVal;
  }
}
