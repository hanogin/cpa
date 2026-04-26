import { Component, ElementRef, OnInit, Renderer2 } from "@angular/core";
import { FieldType, FieldTypeConfig } from "@ngx-formly/core";
import { Observable, of, startWith, switchMap } from "rxjs";
import { ApiService, UtilService } from "src/app/_core/services";


@Component({
  template: `
<mat-form-field appearance="outline" class="custom-picker custom-select-field">
    <mat-label>{{this.field.props.label}}</mat-label>
    <mtx-select
        [dropdownPosition]="'bottom'"
        class="custom-select"
        [items]="items" 
        [multiple]="!singleSelect"
        bindLabel="label"
        [selectableGroupAsModel]="false" 
        [closeOnSelect]="singleSelect"
        bindValue="value"
        [required]="required"
        [formControl]="formControl">

        <ng-template ng-multi-label-tmp let-items="items" let-clear="clear">
            <div *ngIf="formControl?.value.length == 1" >
                <div>
                    <span>{{items[0].label}}</span>
                </div>
            </div>
            <div *ngIf="formControl?.value.length > 1">
                <div>
                    <span>{{ formControl?.value.length }} נבחרו</span>
                </div>
            </div>
        </ng-template>

        <ng-template ng-option-tmp let-item="item" let-item$="item$" let-index="index">
            <div class="dropdown-divider"></div>
            <div class="options-wrapper">
            <div  *ngIf="singleSelect">{{item.label}}</div>
            <div [ngSwitch]="index" *ngIf="!singleSelect">
                <div *ngSwitchCase="0" >
                    <input 
                      id="select-all" 
                      type="checkbox"
                      (change)="toggleSelectAll($event)" 
                      [checked]="selectAllChecked"
                      [(ngModel)]="selectAllChecked"
                      [ngModelOptions]="{ standalone : true }" 
                    />
                    בחר הכל
                </div>
                <div *ngSwitchDefault>
                    <input 
                        id="item-{{index}}" 
                        type="checkbox"
                        [(ngModel)]="item$.selected"
                        [ngModelOptions]="{ standalone : true }" 
                    />
                    {{item.label}}
                </div>
            </div>
            </div>
        </ng-template>
    </mtx-select>
</mat-form-field>


  `,
  styleUrls: ['./formly-autocomplete-mtx-all.component.scss'],
})
export class FormlyAutocompleteMtxAllComponent extends FieldType<FieldTypeConfig> implements OnInit {

  selectAllChecked: boolean = false;

  singleSelect: boolean = false;
  required: boolean = false;

  items: any[];
  bindeLabel;
  bindeValue

  data: any[] | Observable<any[]>;

  constructor(
    private utilService: UtilService,
    private http: ApiService,
  ) {
    super();
  }

  ngOnInit() {
    this.singleSelect = this.props.singleSelect;
    this.required = this.props.required;
    this.loadData();
  }

  toggleSelectAll(event: Event) {
    console.log('press')
    const checked = (event.target as HTMLInputElement).checked;

    this.selectAllChecked = checked;
    this.items.forEach(item => item.selected = checked);

    const selectedItems = this.items.filter((item, index) => item.selected && index !== 0)
      .map(item => item.value);
    this.formControl.setValue(selectedItems);
  }

  allSelected() {
    return this.items.length && this.items.every(item => item.selected);
  }

  loadData() {
    if (this.field.props.url) {
      this.http.postGeneric(null, this.field.props.url)
        .subscribe(item => {
          this.items = item;
          if (!this.singleSelect)
            this.items.unshift({ label: 'Select All', value: 'select-all' });
          this.setInitialValue()
        })
    }
    else if (this.props.data) {
      this.props.data
        .subscribe(item => {
          this.items = item;
          if (!this.singleSelect)
            this.items.unshift({ label: 'Select All', value: 'select-all' });
          this.setInitialValue()
        })
    }
    else if (this.props.options) {
      this.items = this.props.options as any[];
      if (!this.singleSelect)
        this.items.unshift({ label: 'Select All', value: 'select-all' });
      this.setInitialValue()
    }
  }

  setInitialValue() {
    const initialValue = this.formControl.value;
    if (initialValue) {
      // Ensure the initial value is properly set after items are loaded
      this.formControl.setValue(initialValue, { emitEvent: false });
    }
  }
}