import { useEffect, useState } from "react";
import { ApiEndpoint } from "../../helpers/enums/ApiEndpointEnum";
import useApi from "../../hooks/useApi";
import { Festival } from "../../models/response_models";
import { ScheduleXCalendar, useCalendarApp } from "@schedule-x/react";
import { createViewWeek, createViewMonthGrid } from "@schedule-x/calendar";
import "@schedule-x/theme-default/dist/calendar.css";
import { createEventsServicePlugin } from "@schedule-x/events-service";
import { createDragAndDropPlugin } from "@schedule-x/drag-and-drop";
import DateFormatter from "../../helpers/DateFormatter";
import Button, { ButtonStyle } from "../../components/buttons/Button";
import { faPlus } from "@fortawesome/free-solid-svg-icons";
import CreateFestivalDialog from "../../components/management/festivals/CreateFestivalDialog";
import { useDialogs } from "../../hooks/useDialogs";
import FestivalClickDialog from "../../components/management/festivals/FestivalClickDialog";

const FestivalsManagement = () => {
  const { data: items, get: getItems } = useApi<Festival>(ApiEndpoint.Festival);

  const [festivals, setFestivals] = useState<Festival[]>([]);

  useEffect(() => {
    getItems({ id: undefined, queryParams: undefined });
  }, []);
  useEffect(() => {
    console.log(items);
    setFestivals(items.filter((item) => item.festivalStatus === "Active"));
  }, [items]);

  const [eventsService] = useState(() => createEventsServicePlugin());
  const [dragAndDrop] = useState(() => createDragAndDropPlugin());
  const calendar = useCalendarApp({
    views: [createViewMonthGrid(), createViewWeek()],
    selectedDate: DateFormatter.ToCalendarDate(new Date()),
    callbacks: {
      onEventClick(calendarEvent) {
        onModify({
          ...calendarEvent,
          start: DateFormatter.FromCalendarDateTime(calendarEvent.start),
          end: DateFormatter.FromCalendarDateTime(calendarEvent.end),
        } as Festival);
      },
    },
    plugins: [eventsService, dragAndDrop],
    locale: "pl-PL",
    timezone: Temporal.Now.timeZoneId(),
  });

  useEffect(() => {
    console.log(festivals);
    if (calendar) {
      const formattedFestivals = festivals.map((e) => ({
        ...e,
        start: DateFormatter.ToCalendarDateTime(e.start),
        end: DateFormatter.ToCalendarDateTime(e.end),
      }));
      console.log(festivals);
      eventsService.set(formattedFestivals);
      console.log(eventsService.getAll());
    }
  }, [festivals, calendar, eventsService]);

  const {
    createDialog,
    modifyDialog,
    itemToModify,
    onDialogClose,
    onModify,
    onCreate,
    closeDialogsAndSetValuesToDefault,
  } = useDialogs<Festival>();

  const reloadItemsAfterSuccessDialog = () => {
    console.log("reload");
    closeDialogsAndSetValuesToDefault();
    getItems({ id: undefined, queryParams: undefined });
  };

  return (
    items && (
      <div className="w-full px-5 flex flex-col justify-center items-center gap-4">
        <CreateFestivalDialog
          minWidth={1000}
          maxWidth={1000}
          ref={createDialog}
          onDialogClose={onDialogClose}
          onDialogSuccess={reloadItemsAfterSuccessDialog}
        />
        <FestivalClickDialog
          minWidth={700}
          ref={modifyDialog}
          item={itemToModify}
          onDialogSuccess={reloadItemsAfterSuccessDialog}
          onDialogClose={onDialogClose}
        />
        <div className="flex flex-row justify-between items-center w-full px-6">
          <h2 className="text-textPrimary">Festiwale</h2>
          <Button
            text="Dodaj"
            width={110}
            icon={faPlus}
            iconSize={18}
            height={45}
            style={ButtonStyle.Primary}
            rounded="rounded-md"
            action={onCreate}
          />
        </div>
        <div className="w-full">
          <ScheduleXCalendar calendarApp={calendar} />
        </div>
      </div>
    )
  );
};
export default FestivalsManagement;
