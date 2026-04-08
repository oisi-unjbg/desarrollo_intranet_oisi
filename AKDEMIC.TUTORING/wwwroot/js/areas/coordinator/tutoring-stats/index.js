var SchoolStats = function () {
    var careerId = $("#Id").val();
    var termId = $("#TermId").val();
    var quantity = $("#quantitySessionGroup").val();

    var datatable = {
        tutorStats: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `${location.pathname}/tutor/datatable/get`.proto().parseURL(),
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
                rowCallback: function (row, data, index) {
                    if (data.singleSessions == data.tutoringStudents || data.singleSessions > data.tutoringStudents * 0.75) {
                        //$(row).find('td:eq(4)').addClass("bg-success");
                        $(row).find('td:eq(4)').css("background-color", "#34bfa399");
                    }
                    else if (data.singleSessions > data.tutoringStudents * 0.5) {
                        //$(row).find('td:eq(4)').addClass("bg-warning");
                        $(row).find('td:eq(4)').css("background-color", "#ffb8226e");
                    }
                    else {
                        //$(row).find('td:eq(4)').addClass("bg-danger");
                        $(row).find('td:eq(4)').css("background-color", "#f4516c9e");
                    }



                    if (quantity == 1) {
                        if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                        }

                    }
                    if (quantity == 2) {
                        if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity == 3) {
                        if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                        }
                    }


                    if (quantity == 4) {
                        if (data.multipleSessions >= 4) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                        }
                        else if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                        }
                    }


                    if (quantity == 5) {
                        if (data.multipleSessions >= 5) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                        }
                        if (data.multipleSessions >= 4) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                        }
                    }


                    if (quantity == 6) {
                        if (data.multipleSessions >= 6) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                        }
                        if (data.multipleSessions >= 5) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 4) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity == 7) {
                        if (data.multipleSessions >= 7) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                        }
                        if (data.multipleSessions >= 6) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 5) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 4) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity == 8) {
                        if (data.multipleSessions >= 8) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                        }
                        if (data.multipleSessions >= 7) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 6) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 5) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 4) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity == 9) {
                        if (data.multipleSessions >= 9) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                        }
                        if (data.multipleSessions >= 8) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 7) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 6) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 5) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 4) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity == 10) {
                        if (data.multipleSessions >= 10) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                        }
                        if (data.multipleSessions >= 9) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 8) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 7) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 6) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 5) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 4) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity == 11) {
                        if (data.multipleSessions >= 11) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(15)').css("background-color", "#34bfa399");
                        }
                        if (data.multipleSessions >= 10) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 9) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 8) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 7) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 6) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 5) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 4) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                        }
                    }

                    if (quantity == 12) {
                        if (data.multipleSessions >= 12) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(15)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(16)').css("background-color", "#34bfa399");
                        }
                        if (data.multipleSessions >= 11) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(15)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 10) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 9) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 8) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 7) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 6) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 5) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 4) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                        }
                    }
                    if (quantity == 13) {
                        if (data.multipleSessions >= 13) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(15)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(16)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(17)').css("background-color", "#34bfa399");
                        }
                        if (data.multipleSessions >= 12) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(15)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(16)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 11) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(15)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 10) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 9) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 8) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 7) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 6) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 5) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        if (data.multipleSessions >= 4) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 3) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 2) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        else if (data.multipleSessions >= 1) {
                            $(row).find('td:eq(5)').css("background-color", "#34bfa399");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                        else {
                            $(row).find('td:eq(5)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(6)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(7)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(8)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(9)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(10)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(11)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(12)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(13)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(14)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(15)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(16)').css("background-color", "#f4516c9e");
                            $(row).find('td:eq(17)').css("background-color", "#f4516c9e");
                        }
                    }

                },
                columns: [
                    { title: "Código", data: "userName" },
                    { title: "Tutor", data: "name" },
                    //{ title: "Email", data: "email" },
                    { title: "Tutorados", className: "text-center", data: "tutoringStudents" },
                    { title: "Tutorados (Datos)", className: "text-center", data: "dataTutoringStudents" },
                    { title: "Sesiones Individuales", className: "text-center", data: "singleSessions" },

                    {
                        title: "Sesión Grupal 1",
                        className: "text-center",
                        data: "multipleSessions",
                        render: function (data, type, row) {
                            return data >= 1 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 2",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 2,
                        render: function (data, type, row) {
                            return data >= 2 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 3",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 3,
                        render: function (data, type, row) {
                            return data >= 3 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 4",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 4,
                        render: function (data, type, row) {
                            return data >= 4 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 5",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 5,
                        render: function (data, type, row) {
                            return data >= 5 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 6",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 6,
                        render: function (data, type, row) {
                            return data >= 6 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 7",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 7,
                        render: function (data, type, row) {
                            return data >= 7 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 8",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 8,
                        render: function (data, type, row) {
                            return data >= 8 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 9",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 9,
                        render: function (data, type, row) {
                            return data >= 9 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 10",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 10,
                        render: function (data, type, row) {
                            return data >= 10 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 11",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 11,
                        render: function (data, type, row) {
                            return data >= 11 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 12",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 12,
                        render: function (data, type, row) {
                            return data >= 12 ? "Sí" : "No";
                        }
                    },
                    {
                        title: "Sesión Grupal 13",
                        className: "text-center",
                        data: "multipleSessions",
                        visible: quantity >= 13,
                        render: function (data, type, row) {
                            return data >= 13 ? "Sí" : "No";
                        }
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
                footerCallback: function (row, data, start, end, display) {
                    var api = this.api(), data;

                    var intVal = function (i) {
                        return typeof i === 'string' ?
                            i.replace(/[\$,]/g, '') * 1 :
                            typeof i === 'number' ?
                                i : 0;
                    };


                    var tutoringStudents = api
                        .column(2)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);


                    var tutoringStudentsInfo = api
                        .column(3)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);


                    var sessionIndi = api
                        .column(4)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    var sessionGroup1 = api
                        .column(5)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(5).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 1) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }

                        }, 0);


                    var sessionGroup2 = api
                        .column(6)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 2) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);


                    var sessionGroup3 = api
                        .column(7)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 3) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var sessionGroup4 = api
                        .column(8)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 4) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var sessionGroup5 = api
                        .column(9)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 5) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var sessionGroup6 = api
                        .column(10)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 6) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var sessionGroup7 = api
                        .column(11)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 7) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var sessionGroup8 = api
                        .column(12)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 8) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var sessionGroup9 = api
                        .column(13)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 9) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var sessionGroup10 = api
                        .column(14)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 10) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var sessionGroup11 = api
                        .column(15)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 11) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var sessionGroup12 = api
                        .column(16)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 12) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var sessionGroup13 = api
                        .column(17)
                        .data()
                        .reduce(function (a, b) {
                            var cur_index = api.column(6).data().indexOf(b);
                            if (api.column(5).data()[cur_index] >= 13) {
                                return parseInt(a) + parseInt(b);
                            }
                            else { return parseInt(a); }
                        }, 0);

                    var count_referred_colum = Number(4) + Number(Number(quantity) + Number(1));
                    var count_attendace_colum = Number(4) + Number(Number(quantity) + Number(2));

                    var referred = api
                        .column(18)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    var attendace = api
                        .column(19)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    $(api.column(2).footer()).html(tutoringStudents);
                    $(api.column(3).footer()).html(tutoringStudentsInfo);
                    $(api.column(4).footer()).html(sessionIndi);
                    $(api.column(5).footer()).html(sessionGroup1);
                    $(api.column(6).footer()).html(sessionGroup2);
                    $(api.column(7).footer()).html(sessionGroup3);
                    $(api.column(8).footer()).html(sessionGroup4);
                    $(api.column(9).footer()).html(sessionGroup5);
                    $(api.column(10).footer()).html(sessionGroup6);
                    $(api.column(11).footer()).html(sessionGroup7);

                    $(api.column(12).footer()).html(sessionGroup8);
                    $(api.column(13).footer()).html(sessionGroup9);
                    $(api.column(14).footer()).html(sessionGroup10);
                    $(api.column(15).footer()).html(sessionGroup11);
                    $(api.column(16).footer()).html(sessionGroup12);
                    $(api.column(17).footer()).html(sessionGroup13);


                    $(api.column(18).footer()).html(referred);
                    $(api.column(19).footer()).html(attendace);
                }
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#tutorStats-data-table").DataTable(this.options);
                    this.events();
                } else {
                    this.object.ajax.reload();
                }

            },
            events: function () {
                $("#tutorStats-data-table").on('click', '.btn-detail', function () {
                    var id = $(this).data("id");
                    window.open(`/coordinador/estadisticas/periodo/${$("#term_filter").val()}/tutor/${id}`.proto().parseURL(), "_blank");
                });
            },
        },
        problemStats: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `${location.pathname}/problemas/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.category = $("#category-filter").val();
                        data.termId = $("#term_filter").val();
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
                    { title: "Categoría", data: "category" },
                    { title: "Código", data: "code" },
                    { title: "Descripción", data: "description" },
                    { title: "Veces Identificado", className: "text-center", data: "count" }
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
                    url: `${location.pathname}/oficina/datatable/get`.proto().parseURL(),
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
                        extend: "pdf",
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

                    var attendance = api
                        .column(2)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    $(api.column(1).footer()).html(referred);
                    $(api.column(2).footer()).html(attendance);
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
                    window.open(`/coordinador/estadisticas/periodo/${$("#term_filter").val()}/oficina/${id}/tutorados`.proto().parseURL(), "_blank");
                });
            }

        },
    }

    var select = {
        init: function () {
            this.categories.init();
            this.terms.init();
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
                    $("#term_filter").select2({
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
                    datatable.tutorStats.reload();
                    datatable.problemStats.reload();
                    datatable.officeStats.reload();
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
                });
            }
        }
    }

    var search = {
        init: function () {
            $("#search-op1").doneTyping(function () {
                datatable.tutorStats.reload();
            });

            $("#search-op2").doneTyping(function () {
                datatable.problemStats.reload();
            });
        }
    };

    var printPdf = {
        init: function () {
            this.tutorStats.init();
            this.problemStats.init();
        },
        tutorStats: {
            init: function () {
                this.event();
            },
            event: function () {
                $("#pdfTutorStats").on("click", function () {
                    var termId = $("#term_filter").val();
                    window.open(`/coordinador/estadisticas/${termId}/pdf-tutor-stats`.proto().parseURL(), "_blank");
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
                    window.open(`/coordinador/estadisticas/${termId}/pdf-problem-school-stats`.proto().parseURL(), "_blank");
                })
            }
        }
    }

    return {
        init: function () {
            select.init();
            search.init();
            printPdf.init();
        }
    }
}();

$(function () {
    SchoolStats.init();
});
