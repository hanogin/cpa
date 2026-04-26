import { Injectable } from '@angular/core';
import { ApiService } from '../_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from '../_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ClientService } from '../client/client.service';

import * as moment from 'moment';

@Injectable({
  providedIn: 'root',
})
export class ClientmonthReportMaamService {
  private clientsMonthlyReportMaamApi = 'clientsMonthlyReportMaam';

  constructor(private http: ApiService, private utilService: UtilService) { }


  uploadMaamFile(eventData) {
    return this.http.postFile(`${this.clientsMonthlyReportMaamApi}/file`, eventData);
  }

  getById(clientMonthlyMaamReportId: number) {
    return this.http.get(`${this.clientsMonthlyReportMaamApi}/${clientMonthlyMaamReportId}`)
  }
}



