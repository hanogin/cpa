import { Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { FormlyFieldConfig, FormlyFormOptions } from '@ngx-formly/core';
import { FormType } from 'src/app/_core/enum';



@Component({
  selector: 'app-form-generator',
  templateUrl: './form-generator.component.html',
  styleUrls: ['./form-generator.component.scss']
})
export class FormGeneratorComponent implements OnInit {

  questionForm: FormGroup

  formType = FormType;

  // form - preview
  model: any = {};
  options: FormlyFormOptions = {};
  fields: FormlyFieldConfig[];
  previewForm = new FormGroup({});

  constructor(
    private _fb: FormBuilder,
    public dialog: MatDialog
  ) {
  }

  questionType = [
    {
      label: 'שאלה קצרה',
      value: this.formType.Input
    },
    {
      label: 'שדה מספרי',
      value: this.formType.Number
    },
    {
      label: 'תאריך',
      value: this.formType.Date
    },
    {
      label: 'בחירה מרשימה',
      value: this.formType.Select
    },
    {
      label: 'כפתורי בחירה',
      value: this.formType.RadioGroup
    },
  ]


  ngOnInit(): void {

    // phaseExecutions: this._fb.group({
    //   PRE: this._fb.array([this.addPhase()])
    // })

    this.questionForm = this._fb.group({
      questions: this._fb.group({
        question: this._fb.array([this.initQuestion()])
      })
    });

    // this.http.postGeneric(null, 'usp_Test')
    //   .subscribe(item => {
    //   })


    this.questionForm.valueChanges.subscribe(value => {
      console.log('name has changed:', value)
    });
  }


  initQuestion() {
    return this._fb.group({
      label: this._fb.control('שם פרטי', Validators.required),
      inputType: this._fb.control('', Validators.required),
      options: this._fb.array([
        this.initOptions()
      ]),
      isRequired: this._fb.control(false, Validators.required),
    });
  }

  addQuestion() {
    this.questionArray.push(this.initQuestion());
  }

  removeQuestion(currentOptionIndex: number) {
    this.questionArray.removeAt(currentOptionIndex);
  }


  initOptions() {
    return this._fb.group({
      label: this._fb.control('', Validators.required),
    })
  }

  //   addOptions(currentQuestion) {
  //     const controlArray = this.questionArray.at(currentQuestion).get('options') as FormArray;
  //     controlArray.push(this.initOptions);


  //     // let options = this.questionArray.at(currentQuestion).get('options');
  //     // options['controls'].push(
  //     //   this.initOptions()
  //     // );
  //   }

  addOptions(currentQuestion: number): void {
    const controlArray = (this.questionArray as FormArray).at(currentQuestion).get('options') as FormArray;
    controlArray.push(this.initOptions()); // Call the method to initialize the FormGroup
  }


  removeOption(currentQuestionIndex: number, currentOptionIndex: number) {
    // get options of current question
    let options = this.questionArray.at(currentQuestionIndex).get('options');

    //remove options at index
    (<FormArray>options).removeAt(currentOptionIndex)
  }


  get questionArray() {
    const control = <FormArray>(<FormGroup>this.questionForm.get('questions')).get('question');
    return control;
  }

  openPreviewForm(templateRef) {

    let controls = this.questionForm.controls;
    this.fields = [
      // {
      //   key: 'Radio',
      //   type: 'radio',
      //   props: {
      //     label: 'Radio',
      //     placeholder: 'Placeholder',
      //     description: 'Description',
      //     required: true,
      //     options: [
      //       { value: 1, label: 'Option 1' },
      //       { value: 2, label: 'Option 2' },
      //       { value: 3, label: 'Option 3' },
      //       { value: 4, label: 'Option 4', disabled: true },
      //     ],
      //   },
      // },
    ];

    let values = this.questionForm.value.questions.question;
    values.forEach(element => {
      let curr: FormlyFieldConfig = {
        key: element.label,
        type: element.inputType,
        props: {
          label: element.label,
          required: element.isRequired,
          options: element.options.map((obj, index) => {
            return { ...obj, value: index + 1 };
          })
        }
      }
      this.fields.push(curr);
    })


    let dialogRef = this.dialog.open(templateRef, {
      width: '500px',
      // data: { name: this.name, animal: this.animal }
    });

    dialogRef.afterClosed().subscribe(result => {
      // this.animal = result;
    });
  }
}
