import { Injectable } from '@angular/core';
import { ApiService } from './_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from './_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ClientService } from './client/client.service';

@Injectable({
    providedIn: 'root',
})
export class MikdamotEmployeeService {

    private mikdamotEmployeesAPI = 'mikdamotEmployees/';


    constructor(
        private http: ApiService,
    ) {

    }

    getMikdamotEmployee(clientId) {
        return this.http.get(`${this.mikdamotEmployeesAPI}client/${clientId}`,)
    }

    create() {

    }

    update() {

    }

    delete(clientBankId) {
        return this.http.delete(`${this.mikdamotEmployeesAPI}${clientBankId}`,)
    }
}