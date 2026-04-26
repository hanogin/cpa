import { Injectable } from '@angular/core';

import { ROUTE_PATH } from '../../consts';
import { ApiService } from '../_api.service';

@Injectable({
    providedIn: 'root',
})
export class OfficeContactService {

    private route = ROUTE_PATH;

    private officeContactsAPI = this.route.officeContact

    constructor(
        private http: ApiService,
    ) {

    }

    getOfficeContact() {
        return this.http.get(`${this.officeContactsAPI}`,)
    }

    create() {

    }

    update() {

    }

    delete(officeContactId) {
        return this.http.delete(`${this.officeContactsAPI}/${officeContactId}`,)
    }
}