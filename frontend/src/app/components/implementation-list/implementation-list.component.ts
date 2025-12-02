import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ImplementationService } from '../../services/implementation.service';
import { ProjectService } from '../../services/project.service';
import { Implementation, ImplementationStage } from '../../models/implementation';
import { Project } from '../../models/project';

@Component({
  selector: 'app-implementation-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './implementation-list.component.html',
  styleUrl: './implementation-list.component.css'
})
export class ImplementationListComponent implements OnInit {
  implementations: Implementation[] = [];
  projects: Project[] = [];
  createForm: FormGroup;
  showCreateModal = false;
  ImplementationStage = ImplementationStage; // For template access

  constructor(
    private implementationService: ImplementationService,
    private projectService: ProjectService,
    private fb: FormBuilder
  ) {
    this.createForm = this.fb.group({
      title: ['', Validators.required],
      projectId: ['', Validators.required],
      description: ['']
    });
  }

  ngOnInit(): void {
    this.loadImplementations();
    this.loadProjects();
  }

  loadImplementations() {
    this.implementationService.getImplementations().subscribe(data => {
      this.implementations = data;
    });
  }

  loadProjects() {
    this.projectService.getProjects().subscribe(data => {
      this.projects = data;
    });
  }

  openCreateModal() {
    this.showCreateModal = true;
  }

  closeCreateModal() {
    this.showCreateModal = false;
    this.createForm.reset();
  }

  createImplementation() {
    if (this.createForm.valid) {
      this.implementationService.createImplementation(this.createForm.value).subscribe(() => {
        this.loadImplementations();
        this.closeCreateModal();
      });
    }
  }

  getProjectName(projectId: string): string {
    return this.projects.find(p => p.id === projectId)?.name || 'Desconhecido';
  }

  getStageName(stage: ImplementationStage): string {
    return ImplementationStage[stage];
  }
}
