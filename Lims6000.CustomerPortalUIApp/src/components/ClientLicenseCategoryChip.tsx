import {IManifest} from "../types/manifests.type.ts";
import {Chip} from "@heroui/react";

interface IProps {
    manifest: IManifest;
}

const ClientLicenseCategoryChip: React.FunctionComponent<IProps> = ({ manifest }) => {
    return (
        <>
            <Chip color={manifest.clientCategory === "Adult" ? "primary" : "secondary"} variant={"flat"}>
                {manifest.clientCategory}
            </Chip>
        </>
    );
}

export default ClientLicenseCategoryChip;