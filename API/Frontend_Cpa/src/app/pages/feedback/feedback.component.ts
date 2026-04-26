import { Component, ElementRef, OnInit, Optional, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FormlyFormOptions, FormlyFieldConfig } from '@ngx-formly/core';
import { ApiService, GlobalService } from 'src/app/_core/services';
import { FormlyType } from '../_shared/formlyCustom/formly.enum';

@Component({
  selector: 'app-feedback',
  templateUrl: './feedback.component.html',
  styleUrls: ['./feedback.component.scss']
})
export class FeedbackComponent implements OnInit {

  feedbackText: string = '';
  rating: number | undefined = 0;

  form = new FormGroup({});
  model: any = {};
  options: FormlyFormOptions = {};
  fields: FormlyFieldConfig[];

  feedbackOptions = [
    { value: 5, label: "מוצלח מאוד", icon: "../../../assets/very-happy-emoji.png" },
    { value: 4, label: "מוצלח", icon: "../../../assets/happy-emoji.png" },
    { value: 3, label: "לא משהו", icon: "../../../assets/neutral-emoji.png" },
    { value: 2, label: "דורש שיפור", icon: "../../../assets/unhappy-emoji.png" },
    { value: 1, label: "התאכזבתי", icon: "../../../assets/very-sad-emoji.png" },
  ];


  constructor(
    private apiService: ApiService,
    private _snackBar: MatSnackBar,
    private globalDataService: GlobalService,
  ) {

  }

  ngOnInit(): void {

    // Init form
    this.initFileds();
  }


  initFileds() {
    this.fields = [
      {
        fieldGroupClassName: 'row',
        fieldGroup: [
          {
            className: 'col feedback-picker',
            key: 'feedbackTypeId',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: 'סוג פידבק',
              data: this.globalDataService.getTTable('FeedbackType'),
            },
          },
          {
            className: 'col feedback-picker',
            key: 'screenTypeId',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: 'בחירת מסך',
              data: this.globalDataService.getTTable('ScreenType'),
            },
          }
        ],
      },
    ];
  }

  rate(rating: number): void {
    this.rating = rating;
  }


  sendFeedback(): void {
    let feddback: any = this.form.value;
    feddback.rating = this.rating;
    feddback.feedbackText = this.feedbackText;


    this.apiService.post('feedbacks', feddback)
      .subscribe(item => {
        this._snackBar.open('משוב נשלח', 'OK', {
          duration: 2000, // Duration in milliseconds (2 seconds in this case)
          horizontalPosition: 'center', // Positioning horizontally
          verticalPosition: 'bottom', // Positioning vertically
        });

        // Reset feedback and rating after sending
        this.form.reset();
        this.rating = 0;
      })
  }

}
