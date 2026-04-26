import { Component, OnInit } from "@angular/core";
import { FieldType, FieldTypeConfig } from "@ngx-formly/core";
import { Observable } from "rxjs";
import { ApiService, UtilService } from "src/app/_core/services";


@Component({
  selector: 'formly-autocomplete-checkboxMtx',
  templateUrl: './formly-autocomplete-checkboxMtx.html',
  styleUrls: ['./formly-autocomplete-checkboxMtx.scss'],
})
export class FormlyAutocompleteCheckboxMtxComponent extends FieldType<FieldTypeConfig> implements OnInit {

  items: any[];

  label;
  data: Observable<any[]>

  constructor(
    private utilService: UtilService,
    private http: ApiService,
  ) {
    super();
  }

  ngOnInit() {
    this.loadData();
  }

  public onSelectAll(event) {
    if (event.checked) {
      const selected = this.items.map(item => item.value);
      this.formControl.patchValue(selected);
    } else {
      this.formControl.patchValue([]);
    }
  }

  public onClearAll() {

  }

  loadData() {
    if (this.field.props.url) {
      this.http.postGeneric(null, this.field.props.url)
        .subscribe(item => {
          this.items = item;
        })
    }
    else {
      this.props.data
        .subscribe(item => {
          this.items = item;
        })
    }
  }
}
