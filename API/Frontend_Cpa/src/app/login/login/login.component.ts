import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthenticationService } from 'src/app/_core/services';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {

  error;
  returnUrl: string;
  loading = false;

  form: FormGroup = new FormGroup({
    email: new FormControl('', [Validators.required, Validators.email]),
    password: new FormControl('', Validators.required),
  });

  constructor(
    private authenticationService: AuthenticationService,
    private route: ActivatedRoute,
    private router: Router,

  ) {
    if (this.authenticationService.currentUser) {
      this.router.navigate(['/pages']);
    }
  }

  ngOnInit(): void {
    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/';
  }

  submit() {
    this.loading = true;
    this.authenticationService.login(this.form.value.email, this.form.value.password)
      .subscribe(
        (data) => {
          this.router.navigate([this.returnUrl]);

        },
        (error) => {
          //Called when error
          this.error = error;

        }
      ).add(() => {
        //Called when operation is complete (both success and error)
        this.loading = false;
      });
  }
}
