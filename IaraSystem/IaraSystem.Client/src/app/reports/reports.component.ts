import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReportService } from '../report.service';
import { PermitService } from '../permit.service';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './reports.component.html',
  styleUrl: './reports.component.css'
})
export class ReportsComponent implements OnInit {
  activeTab = 'expiring';

  topFishermen: any[] = [];
  shipStats: any[] = [];
  carbonStats: any[] = [];
  expiringPermits: any[] = [];

  constructor(
    private reportService: ReportService,
    private permitService: PermitService
  ) { }

  ngOnInit() {
    this.loadAllReports();
  }

  loadAllReports() {
    this.reportService.getTopFishermen().subscribe(data => this.topFishermen = data);
    this.reportService.getShipStats().subscribe(data => this.shipStats = data);
    this.reportService.getCarbonFootprint().subscribe(data => this.carbonStats = data);
    this.permitService.getExpiringPermits(30).subscribe(data => this.expiringPermits = data);
  }
}
