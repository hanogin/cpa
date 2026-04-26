import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';
import * as moment from 'moment'


@Injectable({
    providedIn: 'root',
})
export class UtilService {

    constructor(
        private httpOrigin: HttpClient
    ) { }

    downloadFile(response: HttpResponse<Blob>) {

        // let dataType: any = response.type;
        let binaryData: any[] = [];
        binaryData.push(response.body);
        let downloadLink = document.createElement('a');
        downloadLink.href = window.URL.createObjectURL(new Blob(binaryData));

        const fileName = decodeURIComponent(response.headers.get('x-file-name')).replace(/\+/g, ' ')
        downloadLink.setAttribute('download', fileName);
        document.body.appendChild(downloadLink);
        downloadLink.click();
    }

    private fileToBase64(file: File): Promise<string> {
        return new Promise((resolve, reject) => {
            const reader = new FileReader();
            reader.readAsDataURL(file);
            reader.onload = () => {
                resolve(reader.result as string);
            };
            reader.onerror = (error) => {
                reject(error);
            };
        });
    }

    async filesToBase64(files: File[]): Promise<{ fileAsBase: string, fileName: string, fileType: string }[]> {
        const fileInfos: { fileAsBase: string, fileName: string, fileType: string }[] = [];

        for (const file of files) {
            const base64String = await this.fileToBase64(file);
            let fixBase64 = "";

            let encoded = base64String.replace(/^data:(.*,)?/, '');
            fixBase64 = encoded
            if ((encoded.length % 4) > 0) {
                fixBase64 += '='.repeat(4 - (encoded.length % 4));
            }

            fileInfos.push({
                fileAsBase: fixBase64,
                fileName: file.name,
                fileType: base64String.match(/[^:]\w+\/[\w-+\d.]+(?=;|,)/)[0],
            });
        }

        return fileInfos;
    }



    transformDate(date: string): string {
        if (date == '' || date == null) return ''
        let tempInsertDate = date.split('T');
        let yy = tempInsertDate[0].substr(0, 4);
        let mm = tempInsertDate[0].substr(5, 2);
        let dd = tempInsertDate[0].substr(8, 2);

        return `${tempInsertDate[1].substr(0, 5)} ${dd}/${mm}/${yy}`;
    }

    transformDateAttendece(date: string): string {
        if (date == '' || date == null) return ''
        let tempInsertDate = date.split('T');
        let yy = tempInsertDate[0].substr(0, 4);
        let mm = tempInsertDate[0].substr(5, 2);
        let dd = tempInsertDate[0].substr(8, 2);

        return `${dd}/${mm}/${yy}`;
    }

    buildData(obj) {

        let params: any[] = [];

        for (const key in obj) {

            const element = obj[key];

            let p = {
                ParameterName: key,
                Value: element
            }

            params.push(p);
        }

        let result = {
            Params: params
        };

        return result;
    }

    getCurrentDate(val?: Date): string {
        if (val) {
            return val.toISOString().substring(0, 10);
        } else {
            const currentDate = new Date();
            return currentDate.toISOString().substring(0, 10);
        }
    }

    nullToString(obj) {
        Object.keys(obj).forEach((currentProp) => {
            if ((obj[currentProp] !== null && Array.isArray(obj[currentProp])) || (typeof obj[currentProp] === 'object' && obj[currentProp] !== null)) {
                this.nullToString(obj[currentProp]); return;
            }
            if (obj[currentProp] === null) {
                obj[currentProp] = '';
            }
        });
    }


    getFixDate(dateObj: any): any {

        if (!dateObj || dateObj === "") return "";
        if (typeof dateObj === 'string') return dateObj

        const month = ('0' + (dateObj.getMonth() + 1)).slice(-2);
        const date = ('0' + dateObj.getDate()).slice(-2);
        const year = dateObj.getFullYear();

        let shortDate = year + '-' + month + '-' + date + 'T' + ('0' + dateObj.getHours()).slice(-2) + ':' + ('0' + dateObj.getMinutes()).slice(-2);

        return shortDate;
    }

    
    formatDatetime(value) {
        if (value instanceof Date) {
            const timeIncluded = value.getHours() !== 0 || value.getMinutes() !== 0 || value.getSeconds() !== 0;
            if (timeIncluded) {
                // If time is included, format as datetime
                return moment(value).format('YYYY-MM-DDTHH:mm:ss');
            } else {
                // If only date is present, format as date
                return moment(value).format('YYYY-MM-DD');
            }
        } else if (typeof value === 'string') {
            // If it's a string, try parsing it as a datetime
            const parsedDatetime = moment(value);
            if (parsedDatetime.isValid()) {
                const timeIncluded = parsedDatetime.get('hour') !== 0 || parsedDatetime.get('minute') !== 0 || parsedDatetime.get('second') !== 0;
                if (timeIncluded) {
                    // If time is included, format as datetime
                    return parsedDatetime.format('YYYY-MM-DDTHH:mm:ss');
                } else {
                    // If only date is present, format as date
                    return parsedDatetime.format('YYYY-MM-DD');
                }
            }
        }
    }


    getFixDateForGetQuery(dateObj: any): any {

        if (!dateObj || dateObj === "") return null;
        if (typeof dateObj === 'string') return dateObj

        const month = ('0' + (dateObj.getMonth() + 1)).slice(-2);
        const date = ('0' + dateObj.getDate()).slice(-2);
        const year = dateObj.getFullYear();
        const shortDate = year + '-' + month + '-' + date;

        return shortDate;
    }

    getOnlyDateFromDateTime(dateObj: Date): any {

        const month = ('0' + (dateObj.getMonth() + 1)).slice(-2);
        const date = ('0' + dateObj.getDate()).slice(-2);
        const year = dateObj.getFullYear();
        const shortDate = year + '-' + month + '-' + date;

        return shortDate;
    }


    // Return  '01'
    getMonthPadding(date: Date): string {
        return date.getMonth() < 10 ? '0' + date.getMonth() : date.getMonth().toString();
    }

    addDays(date, days) {
        var result = new Date(date);
        result.setDate(result.getDate() + days);
        return result;
    }

    // getFixDate(dateObj: any): any {

    //     if (!dateObj || dateObj === "") return "";

    //     const month = ('0' + (dateObj.getMonth() + 1)).slice(-2);
    //     const date = ('0' + dateObj.getDate()).slice(-2);
    //     const year = dateObj.getFullYear();
    //     const shortDate = date + '/' + month + '/' +  year;

    //     return shortDate;
    // }
    fixDate(oldDate: Date) {
        let newDate = new Date(oldDate);
        newDate.setMinutes(newDate.getMinutes() + newDate.getTimezoneOffset());

        return newDate;
    }

    createDateFromString(date: string): Date {
        var yr1 = parseInt(date.substring(0, 4));
        var mon1 = parseInt(date.substring(5, 7));
        var dt1 = parseInt(date.substring(8, 10));

        return new Date(yr1, mon1 - 1, dt1);
    }

    convertDateToHebrew(val: Date): Observable<any> {
        let path = 'https://www.hebcal.com/converter/';
        // let date = new Date(val)
        //?gd=14&gm=9&gy=2018&g2h=1&cfg=json
        let d = val.getDate()
        let m = val.getMonth() + 1;
        let y = val.getFullYear();

        return this.httpOrigin.get(`${path}?gd=${d}&gm=${m}&gy=${y}&g2h=1&cfg=json`);
    }

    getHebHoliday(startDate: Date, endDate: Date): Observable<any> {
        let query = `https://www.hebcal.com/hebcal?v=1&cfg=json&maj=on&start=${this.getFixDateForGetQuery(startDate)}&end=${this.getFixDateForGetQuery(endDate)}&lg=he&hdp=1&cfg=json`
        return this.httpOrigin.get(`${query}`);
    }

    uniq(a, param) {
        return a.filter(function (item, pos, array) {
            return array.map(function (mapItem) { return mapItem[param]; }).indexOf(item[param]) === pos;
        })
    }

    copyObjectToObject(value) {
        return Object.assign({}, value)
    }
    copyObjectToArr(value) {
        return Object.assign([], value)
    }

    areAllPropertiesNullAndUndefined(obj: any) {
        for (let key in obj) {
            if (obj[key] !== null && obj[key] !== undefined) {
                return false;
            }
        }
        return true;
    }

    // Use this function to filter data in a table
    filterData(search: string, data: any[], columns: any[]): any[] {
        if (!search) {
          return data;
        }
    
        const searchTerm = search.toLowerCase();
    
        const fieldNames = columns
          .filter(col => col.field && col.field !== 'operation')
          .map(col => col.field);
    
        return data.filter(item => {
          return fieldNames.some(key => 
            item[key]?.toString().toLowerCase().includes(searchTerm)
          );
        });
      }
}

