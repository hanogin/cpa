import { Component, OnInit } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import { ClientService } from 'src/app/_core/services';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-export-fees-dialog',
  templateUrl: './export-fees-dialog.component.html',
  styleUrls: ['./export-fees-dialog.component.scss']
})
export class ExportFeesDialogComponent implements OnInit {
  selectedMonths: number | null = null;
  comment: string = '';
  months: number[] = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12];
  isLoading = false;

  constructor(
    public dialogRef: MatDialogRef<ExportFeesDialogComponent>,
    private clientService: ClientService,
    private snackBar: MatSnackBar
  ) { }

  ngOnInit(): void {
  }

  onExport(): void {
    if (!this.selectedMonths) {
      this.snackBar.open('אנא בחר כמות חודשים', 'סגור', {
        duration: 3000,
        verticalPosition: 'top',
        panelClass: ['customSnack'],
      });
      return;
    }

    this.isLoading = true;
    this.clientService.exportFeesToExcel(this.selectedMonths, this.comment).subscribe({
      next: (blob: Blob) => {
        if (blob) {
          // Create download link
          const url = window.URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = `ClientFees_${this.selectedMonths}Months_${new Date().getTime()}.xlsx`;
          link.click();
          
          // Clean up
          window.URL.revokeObjectURL(url);
          
          this.snackBar.open('הקובץ הורד בהצלחה', 'סגור', {
            duration: 3000,
            verticalPosition: 'top',
            panelClass: ['customSnack'],
          });
          
          this.isLoading = false;
          this.dialogRef.close();
        }
      },
      error: (error) => {
        console.error('Error exporting fees:', error);
        this.snackBar.open('שגיאה בהורדת הקובץ', 'סגור', {
          duration: 3000,
          verticalPosition: 'top',
          panelClass: ['customSnack'],
        });
        this.isLoading = false;
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
