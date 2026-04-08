var TutoringStats = function () {
    var quantity = $("#quantitySessionGroup").val();

    var greenPassPercentage = parseFloat($("#greenPassPercentage").val()) / 100;
    var yellowPassPercentage = parseFloat($("#yellowPassPercentage").val()) / 100;
    var chart2 = null;
    var chart3 = null;
    var chart5 = null;
    var chart6 = null;
    var chart7 = null;
    var chart8 = null;

    var datatable = {
        careersStats: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/estadisticas/por-escuela/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_filter").val();
                        data.search = $("#search-op1").val();
                    }
                },
                pageLength: 20,
                orderable: [],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: "csv",
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]
                        },
                        className: "btn m-btn m-btn--icon",
                        text: "<i class='la la-quote-right'></i><span>CSV</span>",
                        titleAttr: "CSV",
                        footer: true
                    },
                    {
                        extend: "excel",
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]
                        },
                        className: "btn m-btn m-btn--icon",
                        text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                        titleAttr: "Excel",
                        footer: true
                    }
                ],
                columns: [
                    { title: "Código", data: "code" },
                    { title: "Escuela", data: "name" },
                    { title: "Tutores", className: "text-center", data: "tutors" },
                    { title: "Tutores (Datos)", className: "text-center", data: "dataTutors" },
                    { title: "Tutorados", className: "text-center", data: "tutoringStudents" },
                    { title: "Tutorados (Datos)", className: "text-center", data: "dataTutoringStudents" },

                    { title: "Sesiones Individuales", className: "text-center", data: "singleSessions" },

                    { title: "Sesión Grupal 1", className: "text-center", data: "groupSessions1" },
                    {
                        title: "Sesión Grupal 2",
                        className: "text-center",
                        data: "groupSessions2",
                        visible: quantity >= 2
                    },
                    {
                        title: "Sesión Grupal 3",
                        className: "text-center",
                        data: "groupSessions3",
                        visible: quantity >= 3
                    },
                    {
                        title: "Sesión Grupal 4",
                        className: "text-center",
                        data: "groupSessions4",
                        visible: quantity >= 4
                    },
                    {
                        title: "Sesión Grupal 5",
                        className: "text-center",
                        data: "groupSessions5",
                        visible: quantity >= 5
                    },
                    {
                        title: "Sesión Grupal 6",
                        className: "text-center",
                        data: "groupSessions6",
                        visible: quantity >= 6
                    },
                    {
                        title: "Sesión Grupal 7",
                        className: "text-center",
                        data: "groupSessions7",
                        visible: quantity >= 7
                    },
                    {
                        title: "Sesión Grupal 8",
                        className: "text-center",
                        data: "groupSessions8",
                        visible: quantity >= 8
                    },
                    {
                        title: "Sesión Grupal 9",
                        className: "text-center",
                        data: "groupSessions9",
                        visible: quantity >= 9
                    },
                    {
                        title: "Sesión Grupal 10",
                        className: "text-center",
                        data: "groupSessions10",
                        visible: quantity >= 10
                    },
                    {
                        title: "Sesión Grupal 11",
                        className: "text-center",
                        data: "groupSessions11",
                        visible: quantity >= 11
                    },
                    {
                        title: "Sesión Grupal 12",
                        className: "text-center",
                        data: "groupSessions12",
                        visible: quantity >= 12
                    },
                    {
                        title: "Sesión Grupal 13",
                        className: "text-center",
                        data: "groupSessions13",
                        visible: quantity >= 13
                    },
                    { title: "Referidos", className: "text-center", data: "referred" },
                    { title: "Atendidos", className: "text-center", data: "attended" },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            var tmp = "";
                            tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                            tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                            return tmp;
                        }
                    }
                ],
                rowCallback: function (row, data, index) {
                    if (data.singleSessions == data.tutoringStudents || data.singleSessions > data.tutoringStudents * 0.75) {
                        //$(row).find('td:eq(6)').addClass("bg-success");
                        $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                    }
                    else if (data.singleSessions > data.tutoringStudents * 0.5) {
                        //$(row).find('td:eq(6)').addClass("bg-warning");
                        $(row).find('td:eq(6)').css("background-color", "#ffb8226e");
                    }
                    else {
                        //$(row).find('td:eq(6)').addClass("bg-danger");
                        $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                    }

                    if (data.tutors == data.groupSessions1 || data.groupSessions1 > data.tutors * greenPassPercentage) {
                        //$(row).find('td:eq(7)').addClass("bg-success");
                        $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                    }
                    else if (data.groupSessions1 > data.tutors * yellowPassPercentage) {
                        //$(row).find('td:eq(7)').addClass("bg-warning");
                        $(row).find('td:eq(7)').css("background-color", "#ffb8226e");
                    }
                    else {
                        //$(row).find('td:eq(7)').addClass("bg-danger");
                        $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                    }

                    if (quantity >= 2) {
                        if (data.tutors == data.groupSessions2 || data.groupSessions2 > data.tutors * greenPassPercentage) {
                            //$(row).find('td:eq(8)').addClass("bg-success");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions2 > data.tutors * yellowPassPercentage) {
                            //$(row).find('td:eq(8)').addClass("bg-warning");
                            $(row).find('td:eq(8)').css("background-color", "#ffb8226e");
                        }
                        else {
                            //$(row).find('td:eq(8)').addClass("bg-danger");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                        }
                    }


                    if (quantity >= 3) {
                        if (data.tutors == data.groupSessions3 || data.groupSessions3 > data.tutors * greenPassPercentage) {
                            //$(row).find('td:eq(9)').addClass("bg-success");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions3 > data.tutors * yellowPassPercentage) {
                            //$(row).find('td:eq(9)').addClass("bg-warning");
                            $(row).find('td:eq(9)').css("background-color", "#ffb8226e");
                        }
                        else {
                            //$(row).find('td:eq(9)').addClass("bg-danger");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                        }
                    }


                    if (quantity >= 4) {
                        if (data.tutors == data.groupSessions4 || data.groupSessions4 > data.tutors * greenPassPercentage) {
                            //$(row).find('td:eq(9)').addClass("bg-success");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions4 > data.tutors * yellowPassPercentage) {
                            //$(row).find('td:eq(9)').addClass("bg-warning");
                            $(row).find('td:eq(10)').css("background-color", "#ffb8226e");
                        }
                        else {
                            //$(row).find('td:eq(9)').addClass("bg-danger");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                        }
                    }


                    if (quantity >= 5) {
                        if (data.tutors == data.groupSessions5 || data.groupSessions5 > data.tutors * greenPassPercentage) {
                            //$(row).find('td:eq(9)').addClass("bg-success");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions5 > data.tutors * yellowPassPercentage) {
                            //$(row).find('td:eq(9)').addClass("bg-warning");
                            $(row).find('td:eq(11)').css("background-color", "#ffb8226e");
                        }
                        else {
                            //$(row).find('td:eq(9)').addClass("bg-danger");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                        }
                    }


                    if (quantity >= 6) {
                        if (data.tutors == data.groupSessions6 || data.groupSessions6 > data.tutors * greenPassPercentage) {
                            //$(row).find('td:eq(9)').addClass("bg-success");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions6 > data.tutors * yellowPassPercentage) {
                            //$(row).find('td:eq(9)').addClass("bg-warning");
                            $(row).find('td:eq(12)').css("background-color", "#ffb8226e");
                        }
                        else {
                            //$(row).find('td:eq(9)').addClass("bg-danger");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                        }
                    }


                    if (quantity >= 7) {
                        if (data.tutors == data.groupSessions7 || data.groupSessions7 > data.tutors * greenPassPercentage) {
                            //$(row).find('td:eq(9)').addClass("bg-success");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions7 > data.tutors * yellowPassPercentage) {
                            //$(row).find('td:eq(9)').addClass("bg-warning");
                            $(row).find('td:eq(13)').css("background-color", "#ffb8226e");
                        }
                        else {
                            //$(row).find('td:eq(9)').addClass("bg-danger");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity >= 8) {
                        if (data.tutors == data.groupSessions8 || data.groupSessions8 > data.tutors * greenPassPercentage) {
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions8 > data.tutors * yellowPassPercentage) {
                            $(row).find('td:eq(14)').css("background-color", "#ffb8226e");
                        }
                        else {
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity >= 9) {
                        if (data.tutors == data.groupSessions9 || data.groupSessions9 > data.tutors * greenPassPercentage) {
                            $(row).find('td:eq(15)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions9 > data.tutors * yellowPassPercentage) {
                            $(row).find('td:eq(15)').css("background-color", "#ffb8226e");
                        }
                        else {
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity >= 10) {
                        if (data.tutors == data.groupSessions10 || data.groupSessions10 > data.tutors * greenPassPercentage) {
                            $(row).find('td:eq(16)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions10 > data.tutors * yellowPassPercentage) {
                            $(row).find('td:eq(16)').css("background-color", "#ffb8226e");
                        }
                        else {
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity >= 11) {
                        if (data.tutors == data.groupSessions11 || data.groupSessions11 > data.tutors * greenPassPercentage) {
                            $(row).find('td:eq(17)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions11 > data.tutors * yellowPassPercentage) {
                            $(row).find('td:eq(17)').css("background-color", "#ffb8226e");
                        }
                        else {
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity >= 12) {
                        if (data.tutors == data.groupSessions12 || data.groupSessions12 > data.tutors * greenPassPercentage) {
                            $(row).find('td:eq(18)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions12 > data.tutors * yellowPassPercentage) {
                            $(row).find('td:eq(18)').css("background-color", "#ffb8226e");
                        }
                        else {
                            $(row).find('td:eq(18)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity >= 13) {
                        if (data.tutors == data.groupSessions13 || data.groupSessions13 > data.tutors * greenPassPercentage) {
                            $(row).find('td:eq(19)').css("background-color", "#34bfa399");
                        }
                        else if (data.groupSessions13 > data.tutors * yellowPassPercentage) {
                            $(row).find('td:eq(19)').css("background-color", "#ffb8226e");
                        }
                        else {
                            $(row).find('td:eq(19)').css("background-color", "#f4516c9e");
                        }
                    }

                },
                footerCallback: function (row, data, start, end, display) {
                    var api = this.api(), data;

                    var intVal = function (i) {
                        return typeof i === 'string' ?
                            i.replace(/[\$,]/g, '') * 1 :
                            typeof i === 'number' ?
                                i : 0;
                    };

                    var tutors = api
                        .column(2)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    var tutorInfo = api
                        .column(3)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);


                    var tutoringStudents = api
                        .column(4)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);


                    var tutoringStudentsInfo = api
                        .column(5)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);


                    var sessionIndi = api
                        .column(6)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);


                    var sessionGroup1 = api
                        .column(7)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);


                    var sessionGroup2 = api
                        .column(8)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    var sessionGroup3 = api
                        .column(9)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    var sessionGroup4 = api
                        .column(10)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    var sessionGroup5 = api
                        .column(11)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    var sessionGroup6 = api
                        .column(12)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    var sessionGroup7 = api
                        .column(13)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    var sessionGroup8 = api
                        .column(14)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    var sessionGroup9 = api
                        .column(15)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    var sessionGroup10 = api
                        .column(16)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    var sessionGroup11 = api
                        .column(17)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    var sessionGroup12 = api
                        .column(18)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    var sessionGroup13 = api
                        .column(19)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);


                    var count_referred_colum = Number(6) + Number(Number(quantity) + Number(1));
                    var count_attendace_colum = Number(6) + Number(Number(quantity) + Number(2));
                    var referred = api
                        .column(20)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    var attendace = api
                        .column(21)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    $(api.column(2).footer()).html(tutors);
                    $(api.column(3).footer()).html(tutorInfo);
                    $(api.column(4).footer()).html(tutoringStudents);
                    $(api.column(5).footer()).html(tutoringStudentsInfo);
                    $(api.column(6).footer()).html(sessionIndi);
                    $(api.column(7).footer()).html(sessionGroup1);
                    $(api.column(8).footer()).html(sessionGroup2);
                    $(api.column(9).footer()).html(sessionGroup3);
                    $(api.column(10).footer()).html(sessionGroup4);
                    $(api.column(11).footer()).html(sessionGroup5);
                    $(api.column(12).footer()).html(sessionGroup6);
                    $(api.column(13).footer()).html(sessionGroup7);

                    $(api.column(14).footer()).html(sessionGroup8);
                    $(api.column(15).footer()).html(sessionGroup9);
                    $(api.column(16).footer()).html(sessionGroup10);
                    $(api.column(17).footer()).html(sessionGroup11);
                    $(api.column(18).footer()).html(sessionGroup12);
                    $(api.column(19).footer()).html(sessionGroup13);

                    $(api.column(20).footer()).html(referred);
                    $(api.column(21).footer()).html(attendace);
                }
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#careerStats-data-table").DataTable(this.options);
                    this.events();
                } else {
                    this.object.ajax.reload();
                }
            },
            events: function () {
                $("#careerStats-data-table").on('click', '.btn-detail', function () {
                    var id = $(this).data("id");
                    window.open(`/reporte/estadisticas/periodo/${$("#term_filter").val()}/escuela/${id}`.proto().parseURL(), "_blank");
                });
            }
        },
        problemStats: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/estadisticas/problemas/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_filter").val();
                        data.category = $("#category-filter").val();
                        data.search = $("#search-op2").val();
                    }
                },
                pageLength: 20,
                orderable: [],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: "csv",
                        className: "btn m-btn m-btn--icon",
                        text: "<i class='la la-quote-right'></i><span>CSV</span>",
                        titleAttr: "CSV",
                        footer: true
                    },
                    {
                        extend: "excel",
                        className: "btn m-btn m-btn--icon",
                        text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                        titleAttr: "Excel",
                        footer: true
                    }
                ],
                columns: [
                    {
                        title: "Categoría",
                        data: "category"
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Veces Identificado",
                        className: "text-center",
                        data: "count"
                    }
                ],
                footerCallback: function (row, data, start, end, display) {
                    var api = this.api(), data;

                    // converting to interger to find total
                    var intVal = function (i) {
                        return typeof i === 'string' ?
                            i.replace(/[\$,]/g, '') * 1 :
                            typeof i === 'number' ?
                                i : 0;
                    };

                    var monTotal = api
                        .column(3)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    $(api.column(3).footer()).html(monTotal);
                }
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#problemStats-data-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }
            },
        },
        officeStats: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/estadisticas/oficina/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_filter").val();
                    }
                },
                pageLength: 20,
                orderable: [],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: "csv",
                        exportOptions: {
                            columns: [0, 1, 2]
                        },
                        className: "btn m-btn m-btn--icon",
                        text: "<i class='la la-quote-right'></i><span>CSV</span>",
                        titleAttr: "CSV",
                        footer: true
                    },
                    {
                        extend: "excel",
                        exportOptions: {
                            columns: [0, 1, 2]
                        },
                        className: "btn m-btn m-btn--icon",
                        text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                        titleAttr: "Excel",
                        footer: true
                    },
                    {
                        extend: "pdfHtml5",
                        exportOptions: {
                            columns: [0, 1, 2]
                        },
                        className: "btn m-btn m-btn--icon",
                        text: "<i class='la la-file-pdf-o'></i><span>PDF</span>",
                        titleAttr: "PDF",
                        footer: true
                    }
                ],
                columns: [
                    { title: "Oficina", data: "supportOffice" },
                    { title: "Referidos", className: "text-center", data: "referred" },
                    { title: "Atendidos", className: "text-center", data: "attended" },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            var tmp = "";
                            tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                            tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                            return tmp;
                        }
                    }
                ],
                footerCallback: function (row, data, start, end, display) {
                    var api = this.api(), data;

                    // converting to interger to find total
                    var intVal = function (i) {
                        return typeof i === 'string' ?
                            i.replace(/[\$,]/g, '') * 1 :
                            typeof i === 'number' ?
                                i : 0;
                    };

                    var referred = api
                        .column(1)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    var attendace = api
                        .column(2)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    $(api.column(1).footer()).html(referred);
                    $(api.column(2).footer()).html(attendace);

                }
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#officeStats-data-table").DataTable(this.options);
                    this.events();
                } else {
                    this.object.ajax.reload();
                }

            },
            events: function () {
                $("#officeStats-data-table").on('click', '.btn-detail', function () {
                    var id = $(this).data("id");
                    window.open(`/reporte/estadisticas/periodo/${$("#term_filter").val()}/oficina/${id}/tutorados`.proto().parseURL(), "_blank");
                });
            }

        },
    };

    var credits = {
        text: 'Fuente: AKDEMIC',
        href: ''
    };

    var charts = {

        chart2: {
            init: function () {
                $("#graph2_container").blockLoader();
                if (chart2 !== null) {
                    chart2.destroy();
                    chart2 = null;
                }


                $.ajax({
                    url: "/reporte/estadisticas/tutores-y-tutorados-por-carrera/get".proto().parseURL()
                }).done(function (result) {
                    var tlbl = result.map(item => item.longName);
                    Highcharts.chart('graph2_container', {
                        chart: {
                            type: 'areaspline'
                        },
                        title: {
                            text: 'Cantidad de Tutores y Tutorados por Escuela Profesional'
                        },
                        xAxis: {
                            gridLineWidth: 1,
                            title: {
                                text: 'Escuela Profesional'
                            },

                            categories: result.map(item => item.name),
                        },
                        yAxis: {
                            gridLineWidth: 1,
                            crosshair: true,
                            title: {
                                text: 'Cantidad'
                            }
                        },
                        credits: credits,
                        tooltip: {
                            formatter: function () {
                                var str = '';
                                var validate2 = null;
                                $.each(this.points, function (i, point) {
                                    var pt_series_name = point.series.name;
                                    var pt_series_color = point.series.color;
                                    var index = point.point.index;
                                    if (index != validate2)
                                        str += '<strong>' + tlbl[index] + '</strong> <br/>';

                                    str += '<span style="color:' + pt_series_color + '">\u25CF</span>'
                                        + pt_series_name + ': ' + point.y + '<br/>';
                                    validate2 = point.point.index
                                });
                                return str;
                            },
                            shared: true,
                            useHTML: true,

                        },
                        series: [
                            {
                                name: 'Tutores',
                                data: result.map(item => item.tutors),
                                color: "#e8ecb2"
                            }, {
                                name: 'Tutorados',
                                data: result.map(item => item.tutoringStudents),
                                color: "#c9e9fc"
                            }],
                        exporting: {
                            showTable: false,
                            buttons: false
                        }
                    });


                    $("#graph2_container").unblock();
                });
            }
        },

        chart3: {
            init: function (termId) {
                $("#graph3_container").blockLoader();
                if (chart3 !== null) {
                    chart3.destroy();
                    chart3 = null;
                }


                $.ajax({
                    url: `/reporte/estadisticas/sesiones-por-carrera/get?termId=${termId}`.proto().parseURL()
                }).done(function (result) {
                    var tlbl = result.map(item => item.longName);
                    Highcharts.chart('graph3_container', {
                        chart: {
                            type: 'areaspline'
                        },
                        title: {
                            text: "Cantidad de Sesiones Individuales y Grupales por Escuela Profesional"
                        },
                        xAxis: {
                            gridLineWidth: 1,
                            title: {
                                text: 'Escuela Profesional'
                            },

                            categories: result.map(item => item.name),
                        },
                        yAxis: {
                            gridLineWidth: 1,
                            crosshair: true,
                            title: {
                                text: 'Tipo de Sesión'
                            }
                        },
                        credits: credits,
                        tooltip: {
                            formatter: function () {
                                var str = '';
                                var validate2 = null;
                                $.each(this.points, function (i, point) {
                                    var pt_series_name = point.series.name;
                                    var pt_series_color = point.series.color;
                                    var index = point.point.index;
                                    if (index != validate2)
                                        str += '<strong>' + tlbl[index] + '</strong> <br/>';

                                    str += '<span style="color:' + pt_series_color + '">\u25CF</span>'
                                        + pt_series_name + ': ' + point.y + '<br/>';
                                    validate2 = point.point.index
                                });
                                return str;
                            },
                            shared: true,
                            useHTML: true,

                        },
                        series: [
                            {
                                name: 'Individuales',
                                data: result.map(item => item.single),
                                color: "#b1b9a6"
                            }, {
                                name: 'Grupales',
                                data: result.map(item => item.multiple),
                                color: "#f4e7cd"
                            }],
                        exporting: {
                            showTable: false,
                            buttons: false
                        }
                    });


                    $("#graph3_container").unblock();
                });
            }
        },

        chart8: {
            init: function (termId) {
                $("#graph8_container").blockLoader();
                if (chart8 !== null) {
                    chart8.destroy();
                    chart8 = null;
                }


                $.ajax({
                    url: `/reporte/estadisticas/sesiones-individiales-tutorados-por-carrera/get?termId`.proto().parseURL()
                }).done(function (result) {
                    var tlbl = result.map(item => item.longName);
                    Highcharts.chart('graph8_container', {
                        chart: {
                            type: 'areaspline'
                        },
                        title: {
                            text: "Cantidad de Sesiones Individuales y Tutorados por Escuela Profesional"
                        },
                        xAxis: {
                            gridLineWidth: 1,
                            title: {
                                text: 'Escuela Profesional'
                            },

                            categories: result.map(item => item.name),
                        },
                        yAxis: {
                            gridLineWidth: 1,
                            crosshair: true,
                            title: {
                                text: 'Tutorado/Sesión'
                            }
                        },
                        credits: credits,
                        tooltip: {
                            formatter: function () {
                                var str = '';
                                var validate2 = null;
                                $.each(this.points, function (i, point) {
                                    var pt_series_name = point.series.name;
                                    var pt_series_color = point.series.color;
                                    var index = point.point.index;
                                    if (index != validate2)
                                        str += '<strong>' + tlbl[index] + '</strong> <br/>';

                                    str += '<span style="color:' + pt_series_color + '">\u25CF</span>'
                                        + pt_series_name + ': ' + point.y + '<br/>';
                                    validate2 = point.point.index
                                });
                                return str;
                            },
                            shared: true,
                            useHTML: true,
                        },
                        series: [
                            {
                                name: 'Sesiones Individuales',
                                data: result.map(item => item.individualTutoringSessions),
                                color: "#fed0ce"
                            }, {
                                name: 'Tutorados',
                                data: result.map(item => item.tutoringStudents),
                                color: "#b2eae5"
                            }],
                        exporting: {
                            showTable: false,
                            buttons: false
                        }
                    });


                    $("#graph8_container").unblock();
                });
            }
        },
        chart5: {
            init: function (id) {
                $("#graph5_container").blockLoader();
                if (chart5 !== null) {
                    chart5.destroy();
                    chart5 = null;
                }
                $.ajax({
                    url: `/reporte/estadisticas/tutores-y-tutorados/get?careerId=${id}`.proto().parseURL()
                }).done(function (result) {
                    Highcharts.setOptions({
                        colors: ['#ffe0a0', '#f893a4']
                    });

                    Highcharts.chart('graph5_container', {
                        chart: {
                            renderTo: 'container',
                            type: 'pie'
                        },
                        title: {
                            text: "Cantidad de Tutorados y Tutores por Escuela Profesional",
                        },
                        plotOptions: {
                            pie: {
                                shadow: false
                            }
                        },
                        credits: credits,
                        tooltip: {
                            formatter: function () {
                                return '<b>' + '<span style="color:' + this.point.color + '">\u25CF</span>' + this.point.name + '</b>: ' + this.y;
                            }
                        },
                        series: [{
                            data: [["Tutores", result.tutors], ["Tutorados", result.tutoringStudents]],
                            size: '100%',
                            innerSize: '50%',
                            showInLegend: true,
                            dataLabels: {
                                enabled: false
                            }
                        }],
                        exporting: {
                            showTable: false,
                            buttons: false
                        }
                    });
                });
            }
        },

        chart6: {
            init: function (id, termId) {
                $("#graph6_container").blockLoader();
                if (chart6 !== null) {
                    chart6.destroy();
                    chart6 = null;
                }
                $.ajax({
                    url: `/reporte/estadisticas/sesiones/get?careerId=${id}&termId=${termId}`.proto().parseURL()
                }).done(function (result) {
                    Highcharts.setOptions({
                        colors: ['#f893a4', '#7498a5']
                    });

                    Highcharts.chart('graph6_container', {
                        chart: {
                            renderTo: 'container',
                            type: 'pie'
                        },
                        title: {
                            text: "Cantidad de Sesiones Individuales y Grupales por Escuela Profesional",
                        },
                        plotOptions: {
                            pie: {
                                shadow: false
                            }
                        },
                        credits: credits,
                        tooltip: {
                            formatter: function () {
                                return '<b>' + '<span style="color:' + this.point.color + '">\u25CF</span>' + this.point.name + '</b>: ' + this.y;
                            }
                        },
                        series: [{
                            data: [["Individuales", result.single], ["Grupales", result.multiple]],
                            size: '100%',
                            innerSize: '50%',
                            showInLegend: true,
                            dataLabels: {
                                enabled: false
                            }
                        }],
                        exporting: {
                            showTable: false,
                            buttons: false
                        }
                    });

                    $("#graph6_container").unblock();
                });
            }
        },
        chart7: {
            init: function (id, termId) {
                $("#graph7_container").blockLoader();
                if (chart7 !== null) {
                    chart7.destroy();
                    chart7 = null;
                }
                $.ajax({
                    url: `/reporte/estadisticas/problemas-por-categoria/get?careerId=${id}&termId=${termId}`.proto().parseURL()
                }).done(function (result) {

                    var labels = [];
                    var maxColors = ["#d29079", "#f3af78", "#f9cf7a", "#f893a4", "#7498a5"];
                    var colors = [];
                    var data = [];
                    var datasets = [];

                    result.forEach((item, index) => {
                        labels.push(item.name);
                        colors.push(maxColors[index]);
                        data.push(item.count);
                    });

                    if (result.length > 0) {
                        datasets = [
                            {
                                name: labels,
                                y: data,
                                drilldown: labels
                            }
                        ];
                    };

                    Highcharts.setOptions({
                        colors: maxColors
                    });


                    Highcharts.chart('graph7_container', {
                        chart: {
                            type: 'column'
                        },
                        title: {
                            text: "Cantidad de Problemas Identificados por Categoría"
                        },
                        xAxis: {
                            categories: labels,
                            title: {
                                text: 'Categoría'
                            }
                        },
                        yAxis: {
                            min: 0,
                            title: {
                                text: 'Cantidad de Problemas'
                            }
                        },
                        legend: {
                            enabled: false
                        },
                        credits: credits,
                        plotOptions: {
                            series: {
                                borderWidth: 0,
                                dataLabels: {
                                    enabled: true,
                                    format: '{point.y}'
                                }
                            }
                        },
                        series: [{
                            type: 'column',
                            name: 'Número de problemas',
                            colorByPoint: true,
                            data: data,
                            showInLegend: true
                        }],
                        exporting: {
                            showTable: false,
                            buttons: false
                        }

                    });
                    $("#graph7_container").unblock();
                });
            }
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.careers.init();
            this.categories.init();
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items,
                        placeholder: "Período",
                        minimumResultsForSearch: -1
                    });

                    if (result.selected) {
                        $("#term_filter").val(result.selected).trigger("change");
                    }
                });
            },
            events: function () {
                $("#term_filter").on("change", function () {
                    datatable.careersStats.reload();
                    datatable.problemStats.reload();
                    datatable.officeStats.reload();


                    let value = $(this).val();
                    charts.chart3.init(value);
                    charts.chart8.init(value);
                    let careerId6 = $("#career-filter-6").val();
                    if (careerId6) {
                        charts.chart6.init(careerId6, value);
                    }
                    let careerId7 = $("#career-filter-7").val();
                    if (careerId7) {
                        charts.chart7.init(careerId7, value);
                    }
                });
            }
        },
        careers: {
            init: function () { 
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/api/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#career-filter-5").on("change", function () {
                    charts.chart5.init($(this).val());
                });
                $("#career-filter-6").on("change", function () {
                    let termId = $("#term_filter").val();
                    if (termId) {
                        charts.chart6.init($(this).val(), termId);
                    }
                });
                $("#career-filter-7").on("change", function () {
                    let termId = $("#term_filter").val();
                    if (termId) {
                        charts.chart7.init($(this).val(), termId);
                    }
                });
            }
        },
        categories: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#category-filter").select2();
            },
            events: function () {
                $("#category-filter").on("change", function () {
                    datatable.problemStats.reload();
                })
            }
        }
    }

    var printPdf = {
        init: function () {
            this.careerStats.init();
            this.problemStats.init();
        },
        careerStats: {
            init: function () {
                this.event();
            },
            event: function () {
                $("#pdfCareerStats").on("click", function () {
                    var termId = $("#term_filter").val();
                    window.open(`/reporte/estadisticas/${termId}/pdf-career-stats`.proto().parseURL(), "_blank");
                })
            }
        },
        problemStats: {
            init: function () {
                this.event();
            },
            event: function () {
                $("#pdfProblemStats").on("click", function () {
                    var termId = $("#term_filter").val();
                    window.open(`/reporte/estadisticas/${termId}/pdf-problem-stats`.proto().parseURL(), "_blank");
                })
            }
        }
    }

    var search = {
        init: function () {
            $("#search-op1").doneTyping(function () {
                datatable.career.init();
            });

            $("#search-op2").doneTyping(function () {
                datatable.problem.init();
            });
        }
    };

    return {
        init: function () {
            printPdf.init();
            charts.chart2.init();
            charts.chart5.init($("#career-filter-5").val());
            select2.init();
            search.init();
        }
    }
}();

$(function () {
    TutoringStats.init();
});