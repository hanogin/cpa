import { Component, OnInit } from '@angular/core';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { ApiService, CommentOverlayService, UtilService } from 'src/app/_core/services';

@Component({
  selector: 'app-report-month-history',
  templateUrl: './report-month-history.component.html',
  styleUrls: ['./report-month-history.component.scss']
})
export class ReportMonthHistoryComponent implements OnInit {



  search = '';
  dataTable: any[];
  filteredDataTable: any[];

  loading = false;

  columns: MtxGridColumn[] = [
    { header: 'מספר', field: 'index', sortable: true, width: '20px' },
    { header: 'לקוח', field: 'clientName', sortable: true },
    { header: 'תאריך יצירה', field: 'createdAt', sortable: true },
    { header: 'עמודה', field: 'columnName', sortable: true, },
    { header: 'ערך', field: 'columnValue', sortable: true, },
    { header: 'נוצר ע"י', field: 'createdBy', sortable: true, },
  ];

  constructor(
    private apiService: ApiService,
    private utilService: UtilService,
    private commentOverlayService: CommentOverlayService ,
  ) {

  }

  ngOnInit(): void {
    this.getLogs();
  }

  getLogs() {
    
    let data = this.commentOverlayService.getCLientAndReportDate();
    this.loading = true;
    this.apiService.get(`ClientsMonthlyReport/log?clientId=${data.clientId}&reportMonth=${data.reportMonth}`)
      .subscribe((res) => {
        this.dataTable = res;
        this.filteredDataTable = res;
        this.loading = false;
      });
  }

  onSearch() {
    this.filteredDataTable = this.utilService.filterData(this.search, this.dataTable, this.columns);
  }

}
