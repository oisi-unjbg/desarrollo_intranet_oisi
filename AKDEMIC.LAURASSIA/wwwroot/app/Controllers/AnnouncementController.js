var formatoAngularUsed = "DD/MM/YYYY HH:mm";
app.controller('AddEditAnnouncementController', function (readParameters, $scope, $http) {
    $scope.AnnouncementId = readParameters.get("a");
});

app.controller('AnnouncementController', function (readParameters, $scope, $http) {
    $(document).ready(function () {
        $('#box-Announcement').perfectScrollbar();
    });

    //Listar todos los anuncios por seccion del alumno
    $http({
        method: 'GET',
        url: `/web/announcement/listallbysection`,
        params: { s: $scope.SectionId },
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.listAnnouncements = result.data;
        $scope.pages = [];
        for (var i = 0; i < $scope.listAnnouncements.length / 5; i++) {
            $scope.pages.push(i);
        }
        $scope.i = 0;
    }).catch(function (result) {
        $scope.listAnnouncements = [];
    });

    $scope.changePage = function (page) {
        $scope.i = page
    };

    $scope.deleteModal = function (announcementId, title, subtitle, answer) {
        var url = "/web/announcement/delete?a=" + announcementId + "&s=" + $scope.SectionId;
        swal({
            title: title,
            text: subtitle,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: answer,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm)
                document.location.href = url;
        });
    };

    $scope.htmlToPlainText = function (html) {
        jQuery('<div>').html(html).text();
    };
});

app.controller('GeneralAnnouncementController', function (readParameters, $scope, $http) {
    $(document).ready(function () {
        $('#box-Announcement').perfectScrollbar();
    });

    $http({
        method: 'GET',
        url: `/web/announcement/general/list`,
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.listGeneralAnnouncement = result.data;
    }).catch(function (result) {
        $scope.listGeneralAnnouncement = [];
    });
});

app.controller('AddAnnouncementController', function (readParameters, $scope, $http) {
    $scope.getformatDateBaseTodayAdd = function (m1, d1, y1, h1, m1) {
        function addZero(i) {
            if (i < 10) {
                i = "0" + i;
            }
            return i;
        }
        function myFunction(h1, m1) {
            var d = new Date();
            // var x = document.getElementById("demo");
            var h = addZero(d.getHours()) + h1;
            var m = addZero(d.getMinutes()) + m1;
            var s = addZero(d.getSeconds());
            return h + ":" + m;
        }
        function myfunction2(m1, d1, y1) {
            var today = new Date();
            var dd = today.getDate() + d1;
            var mm = today.getMonth() + 1 + m1; //January is 0!
            var yyyy = today.getFullYear() + y1;
            if (dd < 10) {
                dd = '0' + dd
            }
            if (mm < 10) {
                mm = '0' + mm
            }
            return mm + '/' + dd + '/' + yyyy;
        }
        return myfunction2(m1, d1, y1) + ' ' + myFunction(h1, m1);
    }
    $scope.GeneralAnnouncementId = "";
    $scope.Title = "";
    $scope.Content = "";
    $scope.Type = "";
    $scope.DateBegin = "";
    $scope.DateEnd = "";
    $scope.State = false;
    $scope.TitleTouched = false;
    $scope.ContentTouched = false;
    $scope.TypeTouched = false;
    $scope.DateBeginTouched = false;
    $scope.DateEndTouched = false;
    $scope.StateTouched = false;
    $scope.resetData = function () {
        $scope.TitleTouched = false;
        $scope.ContentTouched = false;
        $scope.TypeTouched = false;
        $scope.DateBeginTouched = false;
        $scope.DateEndTouched = false;
        $scope.StateTouched = false;
        $scope.GeneralAnnouncementId = "";
        $scope.Title = "";
        $scope.Content = "";
        $scope.Type = "";
        $scope.DateBegin = "";
        $scope.DateEnd = "";
        $scope.State = false;
    };
    $scope.setstate = function () {
        $scope.State = $scope.State ? false : true;
    }
    $scope.isovermaxorundermincharacters = function (data, min, max) {
        var contdata = data.split('').length;
        if (contdata > min || contdata < max) {
            return false;
        }
        return true;
    }
    $scope.pressTitle = function () {
        $scope.TitleTouched = true;
    }
    $scope.pressTitle = function () {
        $scope.ContentTouched = true;
    }
    $scope.pressType = function () {
        $scope.TypeTouched = true;
    }
    $scope.pressDataBegin = function () {
        $scope.DateBeginTouched = true;
    }
    $scope.pressDataEnd = function () {
        $scope.DateEndTouched = true;
    }
    $scope.pressState = function () {
        $scope.StateTouched = true;
    }
    $scope.getstateTitle = function () {
        if ($scope.Title == undefined) {
            return false;
        }
        if ($scope.Title == '') {
            return false;
        }
        if ($scope.isovermaxorundermincharacters($scope.Title, 1, 75)) {
            return false;
        }
        return true;
    };
    $scope.getstateType = function () {
        if ($scope.Type == undefined) {
            return false;
        }
        if ($scope.Type == '') {
            return false;
        }
        return true;
    };
    $scope.getstateContent = function () {
        if ($scope.Content == undefined) {
            return false;
        }
        if ($scope.Content == '') {
            return false;
        }
        if ($scope.isovermaxorundermincharacters($scope.Content, 1, 500)) {
            return false;
        }
        return true;
    };
    $scope.getstateDateBegin = function () {
        if ($scope.DateBegin == undefined) {
            return false;
        }
        if ($scope.DateBegin == '') {
            return false;
        }
        return true;
    };
    $scope.getstateDateEnd = function () {
        if ($scope.DateEnd == undefined) {
            return false;
        }
        if ($scope.DateEnd == '') {
            return false;
        }
        return true;
    };
    $scope.stateDatesempty = function () {
        if ($scope.DateBegin == undefined || $scope.DateEnd == undefined) {
            return false;
        }
        if ($scope.DateBegin.split('').length == 0 || $scope.DateEnd.split('').length == 0) {
            return false;
        }
        return true;
    }
    $scope.stateDates = function () {
        try {
            if (!$scope.stateDatesempty()) {
                return false;
            }
            var d1 = new Date($scope.DateBegin);
            var d2 = new Date($scope.DateEnd);
            var same = d1.getTime() === d2.getTime();
            var notSame = d1.getTime() !== d2.getTime();
            if (d1.getTime() > d2.getTime()) {
                return false;
            }
            if (d1.getTime() === d2.getTime()) {
                return false;
            }
            return true;
        } catch (ex) {
            return false;
        }
    }
    $scope.stateType = function () {
        if ($scope.Type == undefined) {
            return false;
        }
        if ($scope.Type == '') {
            return false;
        }
        return true;
    }
    $scope.addAnnouncementSate = function () {
        var v1 = $scope.stateDates();
        var v2 = $scope.getstateTitle();
        var v3 = $scope.stateDates();
        var v4 = $scope.getstateContent();
        var v5 = $scope.stateType();
        if (v1 &&
            v2 &&
            v3 &&
            v4 &&
            v5) {
            return true;
        }
        return false;
    }
    $scope.submit = function (url) {
        $http.post('/web' + url,
            {
                'Title': $scope.Title,
                'Content': $scope.Content,
                'DateBegin': $scope.DateBegin,
                'DateEnd': $scope.DateEnd,
                'Type': $scope.Type,
                'State': $scope.State
            });
    }
    $scope.insertEvent = function (event) {
        var request = gapi.client.calendar.events.insert({
            'calendarId': 'primary',
            'resource': event
        });
        request.execute(function (event) {
            appendPre('Event created: ' + event.htmlLink);
        });
    }
});