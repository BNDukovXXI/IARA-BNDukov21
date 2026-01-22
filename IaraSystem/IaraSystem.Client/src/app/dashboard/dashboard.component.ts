import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { PermitService } from '../permit.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  expiringCount: number = 0;

  constructor(private permitService: PermitService) { }

  ngOnInit() {
    this.permitService.getExpiringPermits(30).subscribe(data => {
      this.expiringCount = data.length;
    });
  }
}
