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
export class BankService {

    private bankAPI = 'banks/';

    public cuurentClient: Observable<any>;

    constructor(
        private http: ApiService,
        private clientService: ClientService,
    ) {

    }

    getBanksByClientId(clientId) {
        return this.http.get(`${this.bankAPI}client/${clientId}`,)
    }

    createBank() {

    }

    updateBank() {

    }

    deleteBank(clientBankId) {
        return this.http.delete(`${this.bankAPI}${clientBankId}`,)
    }
}