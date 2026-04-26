import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormControl } from '@angular/forms';
import { ApiService, UtilService } from 'src/app/_core/services';

@Component({
  selector: 'app-custom-select',
  templateUrl: './custom-select.component.html',
  styleUrls: ['./custom-select.component.scss']
})
export class CustomSelectComponent implements OnInit {

  selectedItem: any[];
  items: any[];

  @Input() url: string;
  @Input() label: string;
  @Input() formControl: FormControl;
  @Input() controlName: string;

  @Output() dataChanged: EventEmitter<any[]> = new EventEmitter<any[]>();

  constructor(
    private utilService: UtilService,
    private http: ApiService,
  ) {

  }

  ngOnInit(): void {
    this.loadData();
  }

  handleChange() {
    this.dataChanged.emit(this.selectedItem);
  }

  loadData() {
    this.http.postGeneric(null, this.url)
      .subscribe(item => {
        this.items = item;
      })
  }
}
