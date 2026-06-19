import React, { useState } from "react";
import { NCCard, NCCardHeader, NCCardBody, NCButton, NCInput, NCTextarea, NCCheckbox } from "../../../components/base";

export const PickupTab: React.FC = () => {
  const [pickupAvailable, setPickupAvailable] = useState(true);
  const [pickupCharge, setPickupCharge] = useState(0);
  const [pickupInstructions, setPickupInstructions] = useState("");

  const handleSave = () => {
    // handle save logic
    console.log({
      pickupAvailable,
      pickupCharge,
      pickupInstructions,
    });
  };

  return (
    <div className="h-fit bg-transparent">
      <NCCard>
        <NCCardHeader>
          <h3 className="text-lg font-semibold text-foreground">Pickup Settings</h3>
        </NCCardHeader>
        <NCCardBody className="space-y-4">
          <NCCheckbox 
            isSelected={pickupAvailable}
            onValueChange={setPickupAvailable}
          >
            Pickup Available
          </NCCheckbox>

          {pickupAvailable && (
            <div className="space-y-4 pt-2">
              <div className="flex items-center gap-2">
                <NCInput
                  label="Pickup Charge"
                  type="number"
                  value={pickupCharge.toString()}
                  onChange={(e) => setPickupCharge(Number(e.target.value))}
                  variant="bordered"
                  className="w-48"
                />
                <span className="text-default-600 mt-6">$</span>
              </div>

              <NCTextarea
                label="Additional Pickup Instructions"
                placeholder="Start typing..."
                value={pickupInstructions}
                onChange={(e) => setPickupInstructions(e.target.value)}
                variant="bordered"
                minRows={3}
              />

              <div className="flex justify-end pt-2">
                <NCButton 
                  onPress={handleSave}
                  className="bg-lime-200 hover:bg-lime-300 text-gray-800"
                >
                  Save Changes
                </NCButton>
              </div>
            </div>
          )}
        </NCCardBody>
      </NCCard>
    </div>
  );
};