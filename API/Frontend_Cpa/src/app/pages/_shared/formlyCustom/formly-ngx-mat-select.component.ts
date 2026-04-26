import { Component, OnInit, ViewChild } from "@angular/core";
import { MtxDatetimepickerType } from "@ng-matero/extensions/datetimepicker";
import { FieldType, FieldTypeConfig } from "@ngx-formly/core";
import { Observable, ReplaySubject, Subject, startWith, switchMap, take, takeUntil } from "rxjs";
import * as moment from 'moment'
import { ApiService, UtilService } from "src/app/_core/services";
import { FormControl } from "@angular/forms";
import { MatSelect } from "@angular/material/select";

@Component({
  selector: 'formly-ngx-mat-select',
  template: `
  <mat-form-field color="accent">
  <mat-label>{{this.props.label}}</mat-label>
    <mat-select [formControl]="formControl" [multiple]="true" #multiSelect>
      <mat-option>
        <ngx-mat-select-search [showToggleAllCheckbox]="true"
                              placeholderLabel="חפש"
                               [toggleAllCheckboxIndeterminate]="isIndeterminate"
                               [toggleAllCheckboxChecked]="isChecked"
                               toggleAllCheckboxTooltipMessage="Select All"
                               (toggleAll)="toggleSelectAll($event)"
                               [formControl]="bankMultiFilterCtrl"></ngx-mat-select-search>
      </mat-option>
      <mat-option *ngFor="let item of filteredBanksMulti | async" [value]="item.value">
        {{item[props.bindLabel]}}
      </mat-option>
    </mat-select>
  </mat-form-field>



  `,
})
export class FormlyNgxMatSelectComponent extends FieldType<FieldTypeConfig> implements OnInit {

  items: any[];

  /** list of banks */
  protected banks: any[] = [];

  /** control for the selected bank for multi-selection */

  /** control for the MatSelect filter keyword multi-selection */
  public bankMultiFilterCtrl: FormControl<string> = new FormControl<string>('');

  /** list of banks filtered by search keyword */
  public filteredBanksMulti: ReplaySubject<any[]> = new ReplaySubject<any[]>(1);

  /** local copy of filtered banks to help set the toggle all checkbox state */
  protected filteredBanksCache: any[] = [];

  /** flags to set the toggle all checkbox state */
  isIndeterminate = false;
  isChecked = false;

  @ViewChild('multiSelect', { static: true }) multiSelect: MatSelect;

  /** Subject that emits when the component has been destroyed. */
  protected _onDestroy = new Subject<void>();

  type: MtxDatetimepickerType = 'time';

  data: Observable<any>;

  constructor(
    private utilService: UtilService,
    private http: ApiService,
  ) {
    super();
  }

  loadData() {
    
    if (this.field.props.url) {
      this.http.postGeneric(null, this.field.props.url)
        .subscribe(item => {
          this.initData(item);
          // this.items = item;
        })
    }
    if(this.field.props.customData) {
      this.initData(this.field.props.customData);
    }

    else {
      this.props.data
        .subscribe(item => {
          this.initData(item);
        })
    }
  }

  ngOnInit() {

    this.loadData();
  }

  private initData(data: any[]) {
    this.filteredBanksMulti.next(data.slice());

    // listen for search field value changes
    this.bankMultiFilterCtrl.valueChanges
      .pipe(takeUntil(this._onDestroy))
      .subscribe(() => {
        this.filterBanksMulti();
        this.setToggleAllCheckboxState();
      });

    // listen for multi select field value changes
    this.formControl.valueChanges
      .pipe(takeUntil(this._onDestroy)).subscribe(() => {
        this.setToggleAllCheckboxState();
      });
  }

  ngAfterViewInit() {
    this.setInitialValue();
  }

  ngOnDestroy() {
    this._onDestroy.next();
    this._onDestroy.complete();
  }

  toggleSelectAll(selectAllValue: boolean) {
    this.filteredBanksMulti.pipe(take(1), takeUntil(this._onDestroy))
      .subscribe(val => {
        if (selectAllValue) {
          this.formControl.patchValue(val);
        } else {
          this.formControl.patchValue([]);
        }
      });
  }

  /**
   * Sets the initial value after the filteredBanks are loaded initially
   */
  protected setInitialValue() {
    this.filteredBanksMulti
      .pipe(take(1), takeUntil(this._onDestroy))
      .subscribe(() => {
        // setting the compareWith property to a comparison function
        // triggers initializing the selection according to the initial value of
        // the form control (i.e. _initializeSelection())
        // this needs to be done after the filteredBanks are loaded initially
        // and after the mat-option elements are available
        this.multiSelect.compareWith = (a: any, b: any) => a && b && a.id === b.id;
      });
  }

  protected filterBanksMulti() {
    if (!this.banks) {
      return;
    }
    // get the search keyword
    let search = this.bankMultiFilterCtrl.value;
    if (!search) {
      this.filteredBanksCache = this.banks.slice();
      this.filteredBanksMulti.next(this.filteredBanksCache);
      return;
    } else {
      search = search.toLowerCase();
    }
    // filter the banks
    this.filteredBanksCache = this.banks.filter(bank => bank.name.toLowerCase().indexOf(search) > -1);
    this.filteredBanksMulti.next(this.filteredBanksCache);
  }

  protected setToggleAllCheckboxState() {
    let filteredLength = 0;
    if (this.formControl && this.formControl.value) {
      this.filteredBanksCache.forEach(el => {
        if (this.formControl.value.indexOf(el) > -1) {
          filteredLength++;
        }
      });
      this.isIndeterminate = filteredLength > 0 && filteredLength < this.filteredBanksCache.length;
      this.isChecked = filteredLength > 0 && filteredLength === this.filteredBanksCache.length;
    }
  }
}