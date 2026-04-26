import { Injectable } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import * as moment from 'moment';
import { BehaviorSubject } from 'rxjs';
import { SCREENTYPE } from 'src/app/pages/client-monthly-report/client-monthly-report.component';
import { ApiService } from '../_api.service';
import { UtilService } from '../_util.service';
import { GlobalService } from '../global.service';
import * as _ from 'lodash';
@Injectable({
  providedIn: 'root',
})
export class ClientmonthReportService {
  private clientsMonthlyReportAPI = 'clientsMonthlyReport/';
  private clientsMonthlyReportMaamApi = 'clientsMonthlyReportMaam/';
  private allFormFileds: any = [
    {
      screenType: [SCREENTYPE.Sachar, SCREENTYPE.VAT],
      className: 'contatiner-item',
      key: 'sacharStatusId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalService.getTTable('SacharStatus'),
        label: "שכר",
        bindLabel: 'label',
      },
    },
    {
      screenType: [SCREENTYPE.Sachar, SCREENTYPE.VAT],
      className: 'contatiner-item',
      key: 'bituachLeumiStatusId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalService.getTTable('bituachLeumiStatus'),
        label: "ביטוח לאומי",
        bindLabel: 'label',
      },
    },
    {
      screenType: [SCREENTYPE.Sachar, SCREENTYPE.VAT],
      className: 'contatiner-item',
      key: 'nikuimStatusId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalService.getTTable('nikuimStatus'),
        label: "ניקויים",
        bindLabel: 'label',
      },
    },
    {
      screenType: [SCREENTYPE.Sachar, SCREENTYPE.VAT],
      className: 'contatiner-item',
      key: 'PensiaStatusId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalService.getTTable('PensiaStatus'),
        label: "פנסייה",
        bindLabel: 'label',
      },
    },
    {
      screenType: [SCREENTYPE.Sachar, SCREENTYPE.VAT],
      className: 'contatiner-item',
      key: 'Tofes100StatusId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalService.getTTable('Tofes100Status'),
        label: "טופס 100",
        bindLabel: 'label',
      },
    },

    // הנהלת חשבונות
    {
      screenType: [SCREENTYPE.AtamaotCartisim, SCREENTYPE.TashlumimShidurim, SCREENTYPE.VAT],
      className: 'contatiner-item',
      key: 'maamStatusId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalService.getTTable('maamStatus'),
        label: "מעמ",
        bindLabel: 'label',
      },
    },
    {
      screenType: [SCREENTYPE.AtamaotCartisim, SCREENTYPE.TashlumimShidurim, SCREENTYPE.VAT],
      className: 'contatiner-item',
      key: 'mikdamotStatusId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalService.getTTable('mikdamotStatus'),
        label: "מיקדמות מ.ה",
        bindLabel: 'label',
      },
    },
    {
      screenType: [SCREENTYPE.AtamaotCartisim, SCREENTYPE.TashlumimShidurim, SCREENTYPE.VAT],
      className: 'contatiner-item',
      key: 'ksafimStatusId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalService.getTTable('ksafimStatus'),
        label: "ניהול כספים",
        bindLabel: 'label',
      },
    },
    {
      screenType: [SCREENTYPE.AtamaotCartisim, SCREENTYPE.TashlumimShidurim],
      className: 'contatiner-item',
      key: 'hatamotBankStatusId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalService.getTTable('hatamotBankStatus'),
        label: "התאמות בנק",
        bindLabel: 'label',
      },
    },
    {
      screenType: [SCREENTYPE.AtamaotCartisim, SCREENTYPE.TashlumimShidurim],
      className: 'contatiner-item',
      key: 'HatamotCartisimStatusId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalService.getTTable('HatamotCartisimStatus'),
        label: "התאמות כרטיסים",
        bindLabel: 'label',
      },
    }

  ]
  private searchForm = new FormGroup({});
  // public filterFieldsChanged: BehaviorSubject<any> = new BehaviorSubject<any>(this.allFormFileds);
  // public searchFormChanged: BehaviorSubject<any> = new BehaviorSubject<any>(this.searchForm);
  constructor(private http: ApiService, private utilService: UtilService, private globalService: GlobalService) { }

  getAll(value) {
    // fix date
    let copyObj = this.utilService.copyObjectToObject(value);
    copyObj.reportDate = moment(copyObj.reportDate).format('YYYY-MM-DD');

    return this.http.post(
      `${this.clientsMonthlyReportAPI}search`,
      copyObj
    );
  }

  uploadMaamExcel(eventData) {
    return this.http.postFile(
      `${this.clientsMonthlyReportMaamApi}uploadMaamFile`,
      eventData
    );
  }
  // updateSearchForm(form: FormGroup) {
  //   this.searchForm = form;
  //   this.searchFormChanged.next(this.searchForm);
  // }


  uploadGlobalFile(eventData) {
    return this.http.postFile(
      `${this.clientsMonthlyReportMaamApi}globalFileUpload`,
      eventData
    );
  }

  create(val) {
    let fixObj = {
      ClientId: val.clientId,
      ReportDate: val.reportDate,
      SacharStatusId: val.sacharStatusId,
      BituachLeumiStatusId: val.bituachLeumiStatusId,
      NikuimStatusId: val.nikuimStatusId,
      PensiaStatusId: val.pensiaStatusId,
      Tofes100StatusId: val.tofes100StatusId,
      MaamStatusId: val.maamStatusId,
      MikdamotStatusId: val.mikdamotStatusId,
      KsafimStatusId: val.ksafimStatusId,
      HatamotBankStatusId: val.hatamotBankStatusId,
      HatamotCartisimStatusId: val.hatamotCartisimStatusId,
      BituhLeumiAmount: val.bituhLeumiAmount,
      NikuimAmount: val.nikuimAmount,
      MikdamotAmount: val.mikdamotAmount,
      MaamAmount: val.maamAmount,
      PropName: val.propName,
      PensiaAmount: val.pensiaAmount,
    };

    return this.http.post(`${this.clientsMonthlyReportAPI}`, fixObj);
  }

  update(val) {
    let fixObj = {
      clientMonthlyReportId: val.clientMonthlyReportId,
      SacharStatusId: val.sacharStatusId,
      BituachLeumiStatusId: val.bituachLeumiStatusId,
      NikuimStatusId: val.nikuimStatusId,
      PensiaStatusId: val.pensiaStatusId,
      Tofes100StatusId: val.tofes100StatusId,
      MaamStatusId: val.maamStatusId,
      MikdamotStatusId: val.mikdamotStatusId,
      KsafimStatusId: val.ksafimStatusId,
      HatamotBankStatusId: val.hatamotBankStatusId,
      HatamotCartisimStatusId: val.hatamotCartisimStatusId,
      BituhLeumiAmount: val.bituhLeumiAmount,
      NikuimAmount: val.nikuimAmount,
      MikdamotAmount: val.mikdamotAmount,
      MaamAmount: val.maamAmount,
      PropName: val.propName,
      PensiaAmount: val.pensiaAmount,
    };

    return this.http.put(`${this.clientsMonthlyReportAPI}${val.clientMonthlyReportId}`, fixObj);
  }
}
