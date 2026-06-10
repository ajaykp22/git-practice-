import { Component, signal, OnInit  } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ToastService } from './core/services/toast.service';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  toastMessage: string | null = null;

  constructor(private toast: ToastService) {}
  protected readonly title = signal('timesheet-ui');

  ngOnInit() {
  this.toast.toast$.subscribe(msg => {
    this.toastMessage = msg;

    setTimeout(() => {
      this.toastMessage = null;
    }, 3000);
  });
}
}
