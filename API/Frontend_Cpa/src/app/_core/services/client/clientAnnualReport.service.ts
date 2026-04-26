import { Injectable } from '@angular/core';
import { ApiService } from '../_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from '../_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ClientService } from './client.service';

import * as moment from 'moment'


@Injectable({
    providedIn: 'root',
})
export class ClientAnnualReportService {

    private clientsAnnualReportAPI = 'clientsAnnualReport/';


    constructor(
        private http: ApiService,
    ) {

    }

    getAll(year: string) {
        return this.http.get(`${this.clientsAnnualReportAPI}${year}`,)
    }

    create(val) {
        return this.http.post(`${this.clientsAnnualReportAPI}`, val)
    }

    update(val) {
        return this.http.put(`${this.clientsAnnualReportAPI}`, val)
    }
}